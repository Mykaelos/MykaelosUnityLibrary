using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using TouchPhase = UnityEngine.TouchPhase;

// This class pretends that the Mouse and Screen touches are one and the same.
// This allows easy development and deployment to either a touch device or a mouse-using device.
// Requires the Input System package (com.unity.inputsystem). The old Input class isn't used.
public class TouchManager {
    private static Dictionary<int, TouchPoint> Touches = new Dictionary<int, TouchPoint>();
    private static Dictionary<int, TouchPoint> LastTouches = new Dictionary<int, TouchPoint>();
    private static float LastCheck;

    public const int MOUSE_LEFT_CLICK_ID = 100; // Starting at 100 because that should be more than enough room for real touches.
    public const int MOUSE_RIGHT_CLICK_ID = 101;
    public const int MOUSE_MIDDLE_CLICK_ID = 102;

    protected static List<TouchInputType> TouchInputTypes = new List<TouchInputType>();



    // Statics survive between plays when Domain Reload is disabled, so clear them each time.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset() {
        Touches.Clear();
        LastTouches.Clear();
        LastCheck = 0;
        TouchInputTypes.Clear();
        TouchDragEvent = null;
    }

    public static Dictionary<int, TouchPoint> GetTouches() {
        if (TouchInputTypes.IsNullOrEmpty()) {
            TouchInputTypes.Add(new TouchTouchType());
            TouchInputTypes.Add(new MouseTouchType());
        }

        if (AreTouchesStale()) { // Prevents recalculations during the same frame.
            UpdateTouches();
        }

        return Touches;
    }

    public static bool IsMouse() {
        return Mouse.current != null;
    }

    public static bool IsTouch() {
        return Touchscreen.current != null;
    }

    public static bool HasTouch() {
        return GetTouches().IsNotEmpty();
    }

    static void UpdateTouches() {
        bool isThereATouch = false;
        foreach (var touchInputType in TouchInputTypes) {
            if (touchInputType.IsThereATouch()) {
                isThereATouch = true;
            }
        }

        if (!isThereATouch) {
            if (Touches.Count > 0) {
                Touches.Clear();
            }

            return;
        }

        // Copy over all of the touches to LastTouches, so we can clear and refill Touches.
        LastTouches.Clear();
        foreach (var touchPoint in Touches) {
            LastTouches.Add(touchPoint.Key, touchPoint.Value);
        }
        Touches.Clear();

        LastCheck = Time.time;

        foreach (var touchInputType in TouchInputTypes) {
            touchInputType.UpdateTouches(Touches, LastTouches);
        }
    }

    static bool AreTouchesStale() {
        return Time.time > LastCheck;
    }

    public static TouchDragEvent TouchDragEvent = null;

    // Drags with the right mouse button, or with two fingers. One finger is left free for tapping.
    public static TouchDragEvent UpdateScreenDrag() {
        var touches = GetTouches();

        if (TouchDragEvent == null || !TouchDragEvent.StillDragging(touches)) {
            TouchDragEvent = StartScreenDrag(touches);
            return TouchDragEvent;
        }

        TouchDragEvent.Phase = TouchDragEvent.GetPhase(touches);
        if (TouchDragEvent.Phase == TouchPhase.Moved) {
            TouchDragEvent.CurrentDraggingScreenPoint = TouchDragEvent.GetCenterScreenPoint(touches);
        }

        return TouchDragEvent;
    }

    private static TouchDragEvent StartScreenDrag(Dictionary<int, TouchPoint> touches) {
        var draggingTouchIds = GetDraggingTouchIds(touches);
        if (draggingTouchIds == null) {
            return null;
        }

        var touchDragEvent = new TouchDragEvent() {
            DraggingTouchIds = draggingTouchIds,
            Phase = TouchPhase.Began
        };
        touchDragEvent.StartDraggingScreenPoint = touchDragEvent.GetCenterScreenPoint(touches);
        touchDragEvent.CurrentDraggingScreenPoint = touchDragEvent.StartDraggingScreenPoint;

        return touchDragEvent;
    }

    private static List<int> GetDraggingTouchIds(Dictionary<int, TouchPoint> touches) {
        var rightClick = touches.Get(MOUSE_RIGHT_CLICK_ID);
        if (rightClick != null && !rightClick.IsConsumed() && !IsFinished(rightClick)) {
            return new List<int> { MOUSE_RIGHT_CLICK_ID };
        }

        var fingers = new List<TouchPoint>();
        foreach (var touch in touches.Values) {
            if (touch.ID < MOUSE_LEFT_CLICK_ID && !IsFinished(touch)) {
                fingers.Add(touch);
            }
        }

        if (fingers.Count != 2) {
            return null;
        }

        // Consumed so that the dragging fingers don't also tap on things.
        fingers[0].Consume();
        fingers[1].Consume();
        return new List<int> { fingers[0].ID, fingers[1].ID };
    }

    private static bool IsFinished(TouchPoint touch) {
        return touch.Phase == TouchPhase.Ended || touch.Phase == TouchPhase.Canceled;
    }
}
