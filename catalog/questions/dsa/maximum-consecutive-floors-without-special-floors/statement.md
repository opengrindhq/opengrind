A building has floors numbered from `bottom` to `top`, both included. Some of those floors are special. The list `special` names them, in no particular order.

Find the longest run of consecutive floors in that range that holds no special floor. Return how many floors the run has. If every floor is special, return 0.

## Constraints

- `1 <= special.length <= 10^5`
- `1 <= bottom <= special[i] <= top <= 10^9`
- Every value in `special` is different.
