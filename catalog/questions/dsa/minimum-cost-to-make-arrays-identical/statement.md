You have two lists of integers, `arr` and `brr`, each with `n` values. Values can repeat. Make `arr` equal to `brr`, position by position. Only `arr` can change.

You have two kinds of move, and can use each as many times as you like, in any order:

- **Rearrange.** Cut `arr` into contiguous pieces of any sizes, single elements included, and put the pieces back in any order. Each rearrangement costs `k`, however many pieces you cut.
- **Change a value.** Pick one element and add or subtract a positive integer `x`. This costs `x`.

<figure data-figure="question"></figure>

Return the least total cost.

## Constraints

- `1 <= n <= 10^5`, where both lists have length `n`
- `0 <= k <= 2 * 10^10`
- `-10^5 <= arr[i] <= 10^5`
- `-10^5 <= brr[i] <= 10^5`
