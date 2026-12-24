You are given an integer `n` and a list `blacklist` of distinct integers from 0 to `n - 1`. Build an object that picks a random integer from 0 to `n - 1` that is not in `blacklist`.

Every allowed integer must be equally likely on every pick. Use as few random draws per pick as you can.

<figure data-figure="question"></figure>

Implement the class `Solution`:

- `Solution(n, blacklist, blacklist_size)` sets up the object. `blacklist_size` is the length of `blacklist`.
- `pick()` returns one random allowed integer. The same integer may come back on a later pick.

The blacklist can be empty and can be in any order. At least one integer is always allowed.

## Constraints

- `1 <= n <= 10^9`
- `0 <= blacklist_size <= min(10^5, n - 1)`
- `0 <= blacklist[i] < n`
- All values in `blacklist` are distinct.
- At most `2 * 10^4` calls are made to `pick`.
