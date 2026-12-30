using System.Collections.Generic;
using UnityEngine;

public class TouchDragEvent {
    public List<int> DraggingTouchIds = new List<int>();
    public Vector2 StartDraggingScreenPoint;
    public Vector2 CurrentDraggingScreenPoint;
    public TouchPhase Phase;


    public bool StillDragging(Dictionary<int, TouchPoint> Touches) {
        foreach (var draggingTouchId in DraggingTouchIds) {
            if (!Touches.ContainsKey(draggingTouchId)) {
                return false;
            }
        }
        return true;
    }

    public TouchPoint GetPrimaryTouch(Dictionary<int, TouchPoint> Touches) {
        return Touches.Get(DraggingTouchIds[0]);
    }

    public Vector2 GetCenterScreenPoint(Dictionary<int, TouchPoint> touches) {
        var total = Vector2.zero;
        foreach (var draggingTouchId in DraggingTouchIds) {
            total += touches.Get(draggingTouchId).ScreenPosition;
        }
        return total / DraggingTouchIds.Count;
    }

    // One finished touch ends the whole drag. Otherwise, any moving touch moves it.
    public TouchPhase GetPhase(Dictionary<int, TouchPoint> touches) {
        var phase = TouchPhase.Stationary;
        foreach (var draggingTouchId in DraggingTouchIds) {
            var touch = touches.Get(draggingTouchId);
            if (touch.Phase == TouchPhase.Ended || touch.Phase == TouchPhase.Canceled) {
                return TouchPhase.Ended;
            }
            if (touch.Phase == TouchPhase.Moved) {
                phase = TouchPhase.Moved;
            }
        }
        return phase;
    }
}
