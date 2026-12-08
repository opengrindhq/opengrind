A test has several kinds of questions. Kind `i` has `types[i][0]` questions, and each one is worth `types[i][1]` points.

Given `target` and `types`, count the ways to score exactly `target` points. Pick how many questions to solve of each kind. Questions of the same kind are identical, so solving one of them before another is not a different way.

Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= target <= 1000`
- `1 <= types.length <= 50`
- `types[i].length == 2`
- `1 <= types[i][0], types[i][1] <= 50`
