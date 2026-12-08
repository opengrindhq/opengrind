## Pattern

Keep a fixed-size set of the best candidates seen so far, and drop the worst one each time the set overflows.

## Key insight

Only the k nearest points matter, so the set never needs more than k points. A max-heap keyed by distance gives the farthest kept point at once. A new point that is nearer than that point takes its place, and the farthest one leaves.

## Questions that lead there

1. How many points would a full ranking need to sort? Do you need that ranking, or only the k nearest?
2. If you could hold only k points at a time, which one would you drop when a new point arrives?
3. How quickly can you find the farthest point in a set that keeps changing?
4. Does squaring the distance change which point is farthest? Why not?
5. What does each point cost if it goes into a heap that never holds more than k items?

## Traps

- **Ranking by Manhattan distance.** Ask: "Is (3, 0) really nearer to the origin than (2, 2)?" Let them run `manhattan-trap`.
- **Replacing the last point kept.** Ask: "Is the point you just kept always the farthest one?" Let them run `farthest-not-last`.
- **Equal distances.** When several points tie at the cut-off, any of them is fine. Ask what the checker should accept. Let them run `all-equal-distance`.

## Prerequisites

- Squared distances and comparing them.
- Heaps: push, pop, and reading the top.
