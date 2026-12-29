You are given a list `arr` of distinct integers and a position `k`. Positions count from 0.

Return how many of the values before position `k` are strictly smaller than `arr[k]`. Values after position `k` are not counted, even when they are smaller. If `k` is 0, there is nothing before it, so the answer is 0.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 10^4`
- `0 <= k < arr.length`
- `0 <= arr[i] <= 10^5`
- All values in `arr` are distinct.
