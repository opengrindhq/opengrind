Given a list `arr` of `n` positive integers, a starting index `start`, and a positive integer `x`, run a walk that alternates direction in rounds.

Round 1 looks left, round 2 looks right, round 3 left again, and so on. In each round, look from the current index in that direction for the nearest index whose value is exactly double the value at the current index. If there is none, the walk stops. If there is one, add `x` to the value at the current index, then move to the index you found and start the next round.

Return the array as it is when the walk stops.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `arr`
- `0 <= start < n`
- `1 <= arr[i] <= 10^6`
- `1 <= x <= 10^6`
