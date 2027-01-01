You are given an array `arr` of `n` positive integers, an index `start` and a positive integer `x`. You start at index `start` and walk in rounds.

Round 1 looks left, round 2 looks right, round 3 looks left again, and so on. Each round does this:

1. Look in the round's direction for the nearest index whose value is exactly double the value at your current index.
2. If there is none, the walk stops and nothing changes.
3. If there is one, add `x` to the value at your current index. Then move to the index you found.

Changes stay in the array, so later rounds see them.

<figure data-figure="question"></figure>

Return the array as it is when the walk stops.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `arr`
- `0 <= start < n`
- `1 <= arr[i] <= 10^6`
- `1 <= x <= 10^6`
