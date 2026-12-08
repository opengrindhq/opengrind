## Pattern

Turn each point into an angle, then find the densest run of angles that fits in one window.

## Key insight

Once the directions are sorted, a wedge is a run of neighbours. Slide its start forward and its far end only moves forward, so one pass with two indices finds the best wedge. The wedge can pass east, so the list has to repeat a full turn later.

## Questions that lead there

1. How many wedges would you have to try if you tried one for every possible angle?
2. If the best wedge starts at one point's direction, which other directions can it hold?
3. When the wedge starts somewhere else, does the far end move forward or back?
4. A wedge that is turned past east holds directions near 360 and near 0. How could a sorted list show that?
5. Two points on the same ray: can the wedge hold both? What does that mean for counting?

## Traps

- **Forgetting the wrap.** Ask: "What happens to a wedge that crosses east?" Let them run `wrap-trap`.
- **Collapsing points on one ray.** Ask whether points in the same direction are seen together. Let them run `zero-angle-ray`.
- **Comparing angles exactly.** Ask whether a difference that should be exactly 90 degrees comes out as 90 in floating point. Let them run `exact-right-angle`.
- **Losing the points at the spot.** Ask what is seen when the watcher turns around. Let them run `at-location-two`.

## Prerequisites

- Angles and `atan2`, and comparing angles with a small tolerance.
- Sorting and a two-pointer window over a sorted list.
- Why a window that only moves forward is enough.
