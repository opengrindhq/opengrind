You are given a list `arr` of `n` heights, one for each index, and an integer `k`.

You start at index 0. From index `i` you can jump forward to any index from `i + 1` to `i + k` that exists. A jump costs the absolute difference between the two heights.

Return the least total cost to reach index `n - 1`.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`
- `1 <= k <= n`
- `0 <= arr[i] <= 10^4`
