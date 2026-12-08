## Search from each bomb

Bomb `i` sets off bomb `j` when the squared distance between their centres is no more than the squared radius of `i`. Comparing squares avoids square roots and keeps the arithmetic exact. Each bomb has its own reach, so the links are one way: `i` may set off `j` without `j` setting off `i`.

Start by working out every link. Then, for each bomb in turn, search along the links from it, counting each bomb reached once. The largest count over all starts is the answer. Each search checks at most `n` bombs from each of at most `n` reached bombs, so the total is O(n^3) time. With `n` at most 100 that is about a million checks. The links take O(n^2) space, and each search needs O(n) for its visited list.

Take `bombs = [[1, 1, 2], [2, 2, 2], [3, 3, 2], [10, 10, 1]]`. Bomb 0 reaches bomb 1, since the squared distance is `1 + 1 = 2`, within `2 * 2 = 4`. Bomb 1 reaches bomb 2 the same way. Bomb 0 does not reach bomb 2 directly, since the squared distance is `8`, but bomb 1 carries the blast on.

| Start | Bombs reached | Count |
|---|---|---|
| 0 | 0, 1, 2 | 3 |
| 1 | 1, 0, 2 | 3 |
| 2 | 2, 1, 0 | 3 |
| 3 | 3 | 1 |

The answer is 3.
