You have two arrays, `source` and `target`, of the same length `n`. You also get a list of pairs, `allowed_swaps`. A pair `[a, b]` means you may swap the values at positions `a` and `b` of `source`. Any pair can be used as often as you like, in any order.

After any number of swaps, count the positions where `source` and `target` hold different values. This count is the Hamming distance of the two arrays. Return the smallest Hamming distance you can reach.

## Constraints

- `n == source.length == target.length`
- `1 <= n <= 10^5`
- `1 <= source[i], target[i] <= 10^5`
- `0 <= allowed_swaps.length <= 10^5`
- `allowed_swaps[i].length == 2`
- `0 <= a, b <= n - 1` for each pair `[a, b]`
- `a != b` for each pair
