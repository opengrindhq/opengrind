You get a list `nums` of `n` whole numbers, and two whole numbers `k` and `dist`.

Cut the list into exactly `k` pieces. Each piece is a non-empty run of neighbouring values, and together the pieces cover the whole list in order. The cost of a piece is its first value. The first piece always starts at index 0.

Number the pieces 1 to `k`. Let `s2` be the start index of piece 2, and `sk` the start index of piece `k`. A cut is allowed only when `sk - s2` is at most `dist`.

Return the smallest total cost over all allowed cuts.

## Constraints

- `3 <= n <= 10^5`, where `n` is the length of `nums`
- `1 <= nums[i] <= 10^9`
- `3 <= k <= n`
- `k - 2 <= dist <= n - 2`
