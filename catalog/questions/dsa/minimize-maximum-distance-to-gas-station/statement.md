Gas stations stand on a line at the integer positions in `positions`, sorted in strictly increasing order. You may add `k` new gas stations anywhere on the non-negative side of the line, including at non-integer positions. You may place fewer than `k` if you want.

The gap between two neighbouring stations is the distance between them. After adding the stations, look at the largest gap. Find the smallest value that the largest gap can be.

Return that value. An answer within 0.000001 of the true value is accepted.

## Constraints

- `10 <= positions.length <= 5000`
- `0 <= positions[i] <= 10^9`
- `positions` is sorted in strictly increasing order
- `0 <= k <= 10^5`
