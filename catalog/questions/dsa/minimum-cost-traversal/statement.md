You are given two arrays `a` and `b` of the same length `n`, and two switch costs, `a_to_b` and `b_to_a`.

At each index `i` from 0 to `n - 1`, pick exactly one value: `a[i]` or `b[i]`. You pay every value you pick.

You also pay each time you change arrays between one index and the next:

- `a_to_b` when you go from `a` to `b`
- `b_to_a` when you go from `b` to `a`

Staying on the same array costs nothing extra. You may start on either array for free.

Return the smallest total you can pay.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of both arrays
- `1 <= a[i], b[i] <= 10^4`, all integers
- `0 <= a_to_b, b_to_a <= 10^4`, both integers
