#nullable enable

using UnityEngine;
using UnityEngine.UIElements;

namespace DebugToolkit
{
    internal sealed class DragManipulator : MouseManipulator
    {
        private readonly VisualElement _moveTarget;
        private Vector2 _targetStartPosition;
        private Vector3 _pointerStartPosition;
        private bool _enabled;

        private static readonly EventCallback<PointerDownEvent, DragManipulator> s_pointerDown = static (evt, self) => self.PointerDownHandler(evt);
        private static readonly EventCallback<PointerMoveEvent, DragManipulator> s_pointerMove = static (evt, self) => self.PointerMoveHandler(evt);
        private static readonly EventCallback<PointerUpEvent, DragManipulator> s_pointerUp = static (evt, self) => self.PointerUpHandler(evt);
        private static readonly EventCallback<PointerCaptureOutEvent, DragManipulator> s_pointerCaptureOut = static (evt, self) => self.PointerCaptureOutHandler(evt);

        public DragManipulator(VisualElement moveTarget) => _moveTarget = moveTarget;

        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback(s_pointerDown, this, TrickleDown.TrickleDown);
            target.RegisterCallback(s_pointerMove, this, TrickleDown.TrickleDown);
            target.RegisterCallback(s_pointerUp, this, TrickleDown.TrickleDown);
            target.RegisterCallback(s_pointerCaptureOut, this, TrickleDown.TrickleDown);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback(s_pointerDown, TrickleDown.TrickleDown);
            target.UnregisterCallback(s_pointerMove, TrickleDown.TrickleDown);
            target.UnregisterCallback(s_pointerUp, TrickleDown.TrickleDown);
            target.UnregisterCallback(s_pointerCaptureOut, TrickleDown.TrickleDown);
        }

        private void PointerDownHandler(PointerDownEvent e)
        {
            _targetStartPosition = _moveTarget.resolvedStyle.translate;
            _pointerStartPosition = e.position;
            target.CapturePointer(e.pointerId);
            _enabled = true;
        }

        private void PointerMoveHandler(PointerMoveEvent e)
        {
            if (_enabled && target.HasPointerCapture(e.pointerId))
            {
                var pointerDelta = e.position - _pointerStartPosition;
                _moveTarget.style.translate = new Translate(_targetStartPosition.x + pointerDelta.x, _targetStartPosition.y + pointerDelta.y);
            }
        }

        private void PointerUpHandler(PointerUpEvent e)
        {
            if (_enabled && target.HasPointerCapture(e.pointerId))
            {
                target.ReleasePointer(e.pointerId);
            }
        }

        private void PointerCaptureOutHandler(PointerCaptureOutEvent _) => _enabled = false;
    }
}