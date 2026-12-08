## Track every reachable balance

Read the string left to right. After each position, keep the set of open-bracket counts that some choice of replacements can reach. A locked bracket gives one step, up or down. A free bracket gives two. Drop any count that goes below zero. At the end, the string can be valid exactly when zero is still in the set.

The set is exact, so the answer is right. But it can hold as many counts as there are positions, and each position updates all of them: O(n²) time, O(n) space.

## Keep the lowest and highest reachable count

The reachable counts always form a run with a fixed parity, from a lowest value to a highest value. So two numbers are enough to describe them.

- A locked bracket moves both ends by the same step, up for `(` and down for `)`.
- A free bracket moves the low end down by one (it closes) and the high end up by one (it opens).
- Counts below zero are not allowed, so after each step the low end is at least zero. If the high end ever drops below zero, nothing is reachable, and the answer is no.
- An odd length can never be valid, so check that first.

At the end, the string is valid exactly when zero is reachable, which means the low end is zero.

Walk through example 2, with `s = "))(("` and `locked = "0110"`. The pairs show (low, high) after each position.

| Position | Bracket | Locked | Range after it |
|---|---|---|---|
| 0 | `)` | no | (0, 1) |
| 1 | `)` | yes | (0, 0) |
| 2 | `(` | yes | (1, 1) |
| 3 | `)` | no | (0, 2) |

The low end is 0 at the end, so the answer is true.

The loop does constant work per position: O(n) time, O(1) space.
