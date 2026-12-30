using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using InputTouch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using InputTouchPhase = UnityEngine.InputSystem.TouchPhase;
using TouchPhase = UnityEngine.TouchPhase;

public class TouchTouchType : TouchInputType {


    public TouchTouchType() {
        if (!EnhancedTouchSupport.enabled) {
            EnhancedTouchSupport.Enable();
        }
    }

    public override bool IsThereATouch() {
        return InputTouch.activeTouches.Count > 0;
    }

    public override void UpdateTouches(Dictionary<int, TouchPoint> Touches, Dictionary<int, TouchPoint> LastTouches) {
        foreach (var touch in InputTouch.activeTouches) {
            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(touch.screenPosition);

            // The finger index matches the old Input's fingerId (0, 1, 2...). touchId keeps counting up, and would eventually hit the mouse IDs.
            UpdateTouchInTouchLists(Touches, LastTouches, touch.finger.index, worldPosition, touch.screenPosition, ConvertPhase(touch.phase));
        }
    }

    private TouchPhase ConvertPhase(InputTouchPhase phase) {
        switch (phase) {
            case InputTouchPhase.Began:
                return TouchPhase.Began;
            case InputTouchPhase.Moved:
                return TouchPhase.Moved;
            case InputTouchPhase.Ended:
                return TouchPhase.Ended;
            case InputTouchPhase.Canceled:
                return TouchPhase.Canceled;
            default:
                return TouchPhase.Stationary;
        }
    }
}
