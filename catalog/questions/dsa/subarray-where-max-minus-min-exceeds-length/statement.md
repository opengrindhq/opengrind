You are given a list `arr` of `N` integers. Its positions are numbered from 1 to `N`.

A block is one or more neighbouring entries. A block qualifies when its largest entry minus its smallest entry is greater than the number of entries in the block.

<figure data-figure="question"></figure>

Return `[start, end]`, the first and last position of a block that qualifies. If several blocks qualify, any one of them is accepted. If none does, return `[-1, -1]`.

## Constraints

- `2 <= N <= 10^6`
- `0 <= arr[i] <= 10^9`, and values may repeat
