You are given a list `arr` of positive integers, and two integers `m` and `k`. Values may repeat.

Is there a block of `m` values that appears `k` or more times in a row, back to back? The copies must not overlap, and nothing may sit between them.

Return `true` if such a block exists anywhere in the list, and `false` otherwise.

In the list below, can you find a block of 2 values that appears 3 times in a row?

<figure data-figure="question"></figure>

If the list is too short to hold `k` copies of `m` values, the answer is `false`.

## Constraints

- `2 <= arr.length <= 100`
- `1 <= arr[i] <= 100`
- `1 <= m <= 100`
- `2 <= k <= 100`
