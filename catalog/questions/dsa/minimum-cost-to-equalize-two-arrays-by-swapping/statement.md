You have two arrays, `a` and `b`, of the same length. One swap picks any index `i` in `a` and any index `j` in `b`, and exchanges `a[i]` with `b[j]`. It costs `a[i] + b[j]`, using the values just before the swap.

You may make any number of swaps, including none. In the end, both arrays must hold the same values, each the same number of times. The order inside an array doesn't matter.

Return the smallest total cost, or `-1` if no swaps can do it.

<figure data-figure="question"></figure>

## Constraints

- `1 <= a.length == b.length <= 10^5`
- `0 <= a[i], b[i] <= 10^9`
