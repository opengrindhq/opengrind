There are `n` houses in a row, numbered 1 to n. Neighbouring houses are joined by a street that takes one step to cross. There is also one extra street that joins house `x` to house `y`, and it also takes one step to cross. The two houses can be the same, and `x` can be bigger than `y`.

The distance between two houses is the fewest steps needed to walk from one to the other.

For each step count `k` from 1 to n, count the ordered pairs of different houses `(a, b)` whose distance is exactly `k`. The pair `(a, b)` and the pair `(b, a)` count as two pairs.

Return a list `answer` of length n, where `answer[k - 1]` holds the count for `k` steps.

## Constraints

- `2 <= n <= 100`
- `1 <= x, y <= n`
