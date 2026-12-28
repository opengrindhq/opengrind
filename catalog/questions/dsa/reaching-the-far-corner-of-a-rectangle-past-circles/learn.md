## Pattern

Union-find on shapes. Instead of searching for a route, look for a wall: join circles that meet, and see whether two sides of the rectangle end up in one group.

## Key insight

Every route keeps the left and top edges on one hand and the bottom and right edges on the other. So it is blocked exactly when a chain of circles, each meeting the next inside the rectangle, joins those two sides.

## Questions that lead there

1. Show `question`. Can you see a route? Could you list every route a program might try?
2. If you can't try them all, what would have to be there to stop every one?
3. Which edges does a route keep on its left, and which on its right?
4. Is it enough to look for one circle that reaches both sides? Show `one-by-one`, then step through it.
5. How do you tell whether a circle reaches an edge? What is the nearest point when the centre is past the end of the edge?
6. Show `sides`, then step through it. Why does circle 2 not reach the right edge?
7. When do two circles overlap? Can you test that without a square root?
8. Must every overlap block the way? Show `meeting-point`, one stage at a time.
9. If the dot is outside but the circles also overlap inside, what do you already know about both circles?
10. How would you keep track of which circles hang together, and with which side? Show `pairs`, then step through it.
11. What do you compare at the end, and what does each result mean?

## Traps

- **Looking at each circle alone.** Ask: "What if two circles share the job?" Let them run `trap-two-circle-chain`.
- **Joining circles that overlap only outside.** Ask where the route could ever meet that overlap. Let them run `trap-overlap-outside`.
- **Measuring to the line instead of the edge.** Ask what lies on that line past the corner. Let them run `example-4`.
- **Letting a touch through.** A circle that just touches an edge still blocks it. Let them run `example-2` with a strict comparison.
- **Overflow in C++ or Java.** Ask how large a squared distance gets with coordinates of a billion. Let them run `value-limits-two-far-circles`.

## Prerequisites

- The squared distance between two points.
- Union-find: joining groups, and finding the root of a member.
