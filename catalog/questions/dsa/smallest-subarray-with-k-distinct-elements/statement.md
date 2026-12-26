You are given a list of integers `values` and an integer `k`. Find the shortest part of the list that holds exactly `k` different values. A part is one or more values that sit next to each other in the list.

<figure data-figure="question"></figure>

Return the start and end positions of that part as `[start, end]`. Positions count from 0, and the value at `end` is in the part.

- Values may repeat inside the part. Only the number of different ones must be `k`.
- If several parts are equally short, return the one with the smallest start.
- If no part holds exactly `k` different values, return `[-1, -1]`. `k` may be larger than the length of the list.

## Constraints

- `1 <= values.length <= 200000`
- `1 <= k <= 200000`
- `-100000 <= values[i] <= 100000`
