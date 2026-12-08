## Pattern

Split the value into a part for the earlier point and a part for the later one, then keep the best earlier part that is still in range.

## Key insight

Since x only grows, the distance is the later x minus the earlier x, so the value separates into two parts. As the window slides right, earlier points leave from the front. A point that is no better than a newer, nearer point can be dropped from the back for good, so the queue stays ordered and the best candidate is always at its front.

## Questions that lead there

1. Because x increases, how can you write the distance without absolute values?
2. Can you split the value into one part per point?
3. For a fixed later point, which earlier points are still allowed?
4. Which earlier point should you pair with, if you only care about the best one?
5. When a new point arrives, which earlier points can never be the best again?

## Traps

- **Only neighbours.** Let them run `adjacent-trap`. Ask whether a point two places back could be the better partner.
- **Keeping points out of range.** Let them run `out-of-window-peak`. Ask what happens to a point that is too far away once it reaches the top of the heap.

## Prerequisites

- Monotonic structures: a stack or a queue kept in sorted order.
- Using a double-ended queue, with removal from both ends.
- Heaps, for the alternative with lazy removal.
