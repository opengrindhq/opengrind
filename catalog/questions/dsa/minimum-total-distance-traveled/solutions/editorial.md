## Try every assignment

Hand the robots out one at a time. Each robot may go to any factory that still has room. Try every way of doing this and keep the cheapest total. Every assignment that respects the limits is a real plan, so this always finds the answer. It is slow: with `n` robots and `m` factories there can be up to `m^n` assignments. That is O(m^n) time and O(n) space.

## Blocks of neighbours with dynamic programming

Sort the robots and the factories by position. In a cheapest plan, each factory repairs a run of robots that stand next to each other in that order, so the robots can be split into blocks, one block per factory.

Let `best[i]` be the least total distance to repair the first `i` robots, using the factories seen so far. For each factory in turn, try giving it the last `k` robots, for every `k` up to its limit, and keep the cheapest total. A factory that takes no robots leaves `best` as it was.

Walk through `robot = [-2, 5, 6]` and `factory = [[1, 2], [8, 1]]`. Start with `best = [0, ∞, ∞, ∞]`.

| Factory | `best` after it |
|---|---|
| start | [0, ∞, ∞, ∞] |
| position 1, limit 2 | [0, 3, 7, ∞] |
| position 8, limit 1 | [0, 3, 6, 9] |

The factory at 1 can take one robot (the one at -2, cost 3) or two (at -2 and 5, cost 3 + 4 = 7). Three do not fit. The factory at 8 takes one more robot: the robot at 6 costs 2 on top of `best[2] = 7`, giving 9 for three robots. The answer is `best[3] = 9`.

Each factory tries up to `n` block starts, each with up to `n` block sizes. That is O(n^2 * m) time and O(n) space.
