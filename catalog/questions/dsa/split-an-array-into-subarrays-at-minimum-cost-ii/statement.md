You get a list `nums` of `n` integers, and two integers `k` and `dist`.

Cut the list into exactly `k` pieces. Each piece is a non-empty run of neighbouring values, and together the pieces cover the whole list in order. The cost of a piece is its first value. The first piece always starts at index 0.

There is one more rule. The start of the last piece must be at most `dist` positions after the start of the second piece.

Return the smallest total cost over all allowed cuts.

The picture shows one allowed cut for `nums = [5, 3, 4, 6, 9, 2, 7, 8]`, `k = 3` and `dist = 3`. It isn't the cheapest one.

<figure data-figure="question"></figure>

## Constraints

- `3 <= n <= 10^5`, where `n` is the length of `nums`
- `1 <= nums[i] <= 10^9`
- `3 <= k <= n`
- `k - 2 <= dist <= n - 2`
