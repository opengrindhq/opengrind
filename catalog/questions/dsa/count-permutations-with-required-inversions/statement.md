You are given an integer `n` and a list of pairs, `requirements`. Each pair is `[end_i, cnt_i]`.

An inversion is a pair of positions `i < j` where the value at `i` is larger than the value at `j`.

Count the permutations of the numbers `0` to `n - 1` that meet every requirement. A permutation meets `[end_i, cnt_i]` when its values from position `0` to position `end_i` have exactly `cnt_i` inversions among them.

<figure data-figure="question"></figure>

Return the count modulo `10^9 + 7`. If no permutation meets every requirement, return `0`.

## Constraints

- `2 <= n <= 300`
- `1 <= requirements.length <= n`
- `requirements[i] = [end_i, cnt_i]`
- `0 <= end_i <= n - 1`
- `0 <= cnt_i <= 400`
- Every `end_i` is different.
- At least one `end_i` equals `n - 1`.
