You are given two arrays `a` and `b` of the same length `n`. Every value in both arrays is a positive integer. You are also given two switch costs, `a_to_b` and `b_to_a`.

Pick exactly one value at each index from 0 to `n - 1`: either `a[i]` or `b[i]`. Add every value you pick to your total. Whenever the array you pick at index `i` differs from the one you picked at index `i - 1`, also add a switch cost: `a_to_b` when you change from `a` to `b`, and `b_to_a` when you change from `b` to `a`. Keeping the same array costs nothing extra. No switch cost applies at index 0.

Return the smallest total you can get.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of both arrays
- `1 <= a[i], b[i] <= 10^4`
- `0 <= a_to_b, b_to_a <= 10^4`
