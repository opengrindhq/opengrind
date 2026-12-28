A test has several kinds of questions. Kind `i` has `types[i][0]` questions, and each one is worth `types[i][1]` points.

Count the ways to score exactly `target` points. A way says how many questions you solve of each kind: from none up to all of them.

<figure data-figure="question"></figure>

Questions of the same kind are identical, so which ones you solve, and in what order, doesn't matter. Two different kinds may be worth the same points. They still count as different kinds.

Return the count modulo `10^9 + 7`. If no choice scores exactly `target`, return 0.

## Constraints

- `1 <= target <= 1000`
- `1 <= types.length <= 50`
- `types[i].length == 2`
- `1 <= types[i][0], types[i][1] <= 50`
