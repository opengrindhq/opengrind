## Pattern

Turn each point into a direction, put the directions in order, and slide a window over them. The list is written twice, because directions go round in a circle.

## Key insight

A best wedge can always start at a point, and in the ordered list its points are neighbours. When the start moves forward the far edge does too, so the end of the window never goes back.

## Questions that lead there

1. Show `question`. The watcher can't move. What one number about a point decides whether a wedge holds it?
2. Which point has no such number, and what do we do with it?
3. There is no end of ways to face. Show `turn`. What does the wedge lose when it turns until its first edge touches a point?
4. So which starts are enough to try? Show `every-start`, then step through it.
5. From 315 degrees on to 45 degrees, how far is the turn?
6. How many turns is that for 100,000 points? What is measured again and again?
7. If the directions are in order, where in the list are the points of one wedge?
8. Show `slide`. When the start moves on, can the far edge move back?
9. The wedge that starts at 315 degrees passes east. How can one list show it as an unbroken run? Step to the end.

## Traps

- **Forgetting that directions go round.** Ask: "What comes after 359 degrees?" Let them run `wrap-trap`.
- **Keeping each direction once.** Ask whether two points in the same direction are both seen. Let them run `zero-angle-ray`.
- **Comparing angles exactly.** Ask whether two directions 90 degrees apart always differ by 90 on a computer. Let them run `exact-right-angle`.
- **Losing the points at the spot.** Ask which way the watcher must face to see them. Let them run `at-location-two`.

## Prerequisites

- Angles in degrees, and `atan2` to get a point's direction.
- Sorting, and a window with two ends that only move forward.
- Comparing decimal numbers with a small margin.
