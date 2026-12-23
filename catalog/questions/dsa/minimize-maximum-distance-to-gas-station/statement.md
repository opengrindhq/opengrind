Gas stations stand on a line at the integer positions in `positions`, sorted in strictly increasing order. You may add up to `k` new stations anywhere on the line at position 0 or beyond. A new position doesn't have to be an integer.

Look at the distance between each station and the next one. You want the largest of these distances to be as small as possible.

<figure data-figure="question"></figure>

Return that smallest possible largest distance. An answer within 0.000001 of the true value is accepted.

## Constraints

- `10 <= positions.length <= 5000`
- `0 <= positions[i] <= 10^9`
- `positions` is sorted in strictly increasing order
- `0 <= k <= 10^5`
