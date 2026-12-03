#nullable enable

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DebugToolkit
{
    public class HistoryTextField : TextField
    {
        private readonly Stack<string> _undoStack = new();
        private readonly Stack<string> _redoStack = new();

        private bool _isUndoRedoOperation;

        public HistoryTextField(string label = "") : base(label)
        {
            RegisterCallback<ChangeEvent<string>, HistoryTextField>(static (evt, self) => self.OnValueChanged(evt), this);
            RegisterCallback<KeyDownEvent, HistoryTextField>(static (evt, self) => self.OnKeyDown(evt), this);
        }

        private void OnValueChanged(ChangeEvent<string> evt)
        {
            if (_isUndoRedoOperation)
            {
                return;
            }

            _undoStack.Push(evt.previousValue);
            _redoStack.Clear();
        }

        private void OnKeyDown(KeyDownEvent evt)
        {
            var isCtrlOrCmd = evt.ctrlKey || evt.commandKey;

            if (isCtrlOrCmd)
            {
                if (evt.keyCode == KeyCode.Z && !evt.shiftKey)
                {
                    Undo();
                    evt.StopPropagation();
                }
                else if (evt.keyCode == KeyCode.Y || (evt.keyCode == KeyCode.Z && evt.shiftKey))
                {
                    Redo();
                    evt.StopPropagation();
                }
            }
        }

        private void Undo()
        {
            if (_undoStack.Count > 0)
            {
                _redoStack.Push(value);

                _isUndoRedoOperation = true;
                SetValueWithoutNotify(_undoStack.Pop());
                _isUndoRedoOperation = false;
            }
        }

        private void Redo()
        {
            if (_redoStack.Count > 0)
            {
                _undoStack.Push(value);

                _isUndoRedoOperation = true;
                SetValueWithoutNotify(_redoStack.Pop());
                _isUndoRedoOperation = false;
            }
        }
    }
}