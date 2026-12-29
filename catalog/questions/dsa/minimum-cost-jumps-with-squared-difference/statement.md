You are given two lists of whole numbers, `a` and `b`, each of length `n`, and a whole number `k`.

You start at index `0` and want to reach index `n - 1`. A jump goes forward, from an index `i` to any later index `j`. It costs `(a[i] - a[j])^2 + b[j]`: the gap between the two `a` values, squared, plus the charge for where you land. You start on index `0` without landing there, so `b[0]` is never charged.

You may make at most `k` jumps. Return the least total cost of getting from index `0` to index `n - 1`.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 3000`, where `n` is the length of both lists
- `1 <= k <= 30`
- `0 <= a[i] <= 10^4` and `0 <= b[i] <= 10^4` for every index `i`
- Values may repeat, and neither list is in any particular order.
- Return the answer as a 64-bit integer.
