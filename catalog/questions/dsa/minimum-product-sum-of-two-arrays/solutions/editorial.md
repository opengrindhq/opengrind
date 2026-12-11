## Try every order of a

Go through every order of `a`. For each one, multiply it with `b` position by position, add the products, and keep the smallest total.

It is correct because it checks every possible answer. But there are `n!` orders, and each costs `n` steps to add up: `O(n! * n)` time, `O(n)` space. That is fine for a handful of values and too slow for the largest inputs.

## Pair small with large

Only which value of `a` meets which value of `b` matters. So think in pairs, not positions.

Take any two pairs where `x < x'` are the `a` values and `y < y'` are the `b` values. Pairing them as `x` with `y'` and `x'` with `y` instead of small with small and big with big changes the total by

`(x * y + x' * y') - (x * y' + x' * y) = (x' - x) * (y' - y)`

which is zero or more. So crossing the pairs never raises the total. Starting from any best pairing, keep crossing pairs that go the same way; the total never rises, and you end at the pairing where the smallest `a` meets the largest `b`, the second smallest meets the second largest, and so on. That pairing is therefore a best one.

To build it, sort `a` from small to large and a copy of `b` from large to small, then multiply them position by position. `b` itself never moves: the copy only tells us which `b` value each `a` value meets. Zeros need no special care. Keep the total in a 64-bit integer, since it can reach `10^13`.

Sorting dominates: `O(n log n)` time, `O(n)` space for the copies.

Walking through Example 1, `a = [6, 2, 3]` and `b = [5, 1, 4]`:

| a, small to large | b, large to small | Product |
|---|---|---|
| 2 | 5 | 10 |
| 3 | 4 | 12 |
| 6 | 1 | 6 |

The total is `10 + 12 + 6 = 28`. In `b`'s own order, `a` becomes `[2, 6, 3]`: 2 meets 5, 6 meets 1 and 3 meets 4. The given order of `a` would have totalled `30 + 2 + 12 = 44`.
