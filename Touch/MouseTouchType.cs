using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using TouchPhase = UnityEngine.TouchPhase;

public class MouseTouchType : TouchInputType {


    public override bool IsThereATouch() {
        var mouse = Mouse.current;
        return mouse != null && (IsActive(mouse.leftButton) || IsActive(mouse.rightButton) || IsActive(mouse.middleButton));
    }

    public override void UpdateTouches(Dictionary<int, TouchPoint> Touches, Dictionary<int, TouchPoint> LastTouches) {
        var mouse = Mouse.current;
        if (mouse == null) {
            return;
        }

        UpdateButton(Touches, LastTouches, mouse, mouse.leftButton, TouchManager.MOUSE_LEFT_CLICK_ID);
        UpdateButton(Touches, LastTouches, mouse, mouse.rightButton, TouchManager.MOUSE_RIGHT_CLICK_ID);
        UpdateButton(Touches, LastTouches, mouse, mouse.middleButton, TouchManager.MOUSE_MIDDLE_CLICK_ID);
    }

    private void UpdateButton(Dictionary<int, TouchPoint> touches, Dictionary<int, TouchPoint> lastTouches, Mouse mouse, ButtonControl button, int id) {
        if (!IsActive(button)) {
            return;
        }

        Vector2 screenPosition = mouse.position.ReadValue();
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        var lastTouchPoint = lastTouches.Get(id);
        bool isStationary = lastTouchPoint != null && lastTouchPoint.ScreenPosition == screenPosition;

        TouchPhase phase = button.wasPressedThisFrame ? TouchPhase.Began : button.wasReleasedThisFrame ? TouchPhase.Ended : isStationary ? TouchPhase.Stationary : TouchPhase.Moved;

        UpdateTouchInTouchLists(touches, lastTouches, id, worldPosition, screenPosition, phase);
    }

    private bool IsActive(ButtonControl button) {
        return button.isPressed || button.wasReleasedThisFrame;
    }
}
