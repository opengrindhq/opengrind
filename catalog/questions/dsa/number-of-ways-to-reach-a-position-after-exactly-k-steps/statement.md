You stand at `start_pos` on a number line that goes on forever both ways. Each step moves you exactly one position left or one position right.

Return how many walks take exactly `k` steps from `start_pos` and finish on `end_pos`. Two walks are different if they go different ways at some step. If no walk finishes there, return 0.

<figure data-figure="question"></figure>

A walk may go below position 1, and it may pass over `end_pos` before its last step.

The count can be very large, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= start_pos, end_pos, k <= 1000`
