## Try every move

From `n` there are at most three moves. Trying all of them recursively is correct, but the number of paths grows very fast, so the time grows faster than any fixed power of `n`. It is too slow long before `n` reaches 100,000.

## Fill a table from 1 up

Let `best[v]` be the fewest moves from `v` to 1. Then `best[1]` is 0. For any `v` above 1, the last move onto `v` comes from one of a few smaller values: `v - 1` by subtracting, `v / 2` if `v` is even, or `v / 3` if `v` is divisible by 3. Take the smallest of those counts and add 1. Every value read is smaller than `v`, so filling the table from 1 up to `n` works in one pass.

Walkthrough with `n = 7`:

- best[1] = 0
- best[2] = 1, by halving 2 to 1
- best[3] = 1, by dividing 3 by 3
- best[4] = 2, from 2 by halving
- best[5] = 3, from 4 by subtracting 1
- best[6] = 2, from 3 by halving
- best[7] = 3, from 6 by subtracting 1

So the answer is 3: 7, 6, 3, 1.

Complexity: O(n) time and O(n) space. Each value does at most three lookups, and the table holds `n + 1` numbers.
