Fit a multiclass linear model by gradient descent on a small table of examples. Each example is a row of numbers plus the index of its true class, out of `classes` options. Every weight begins at zero. A class's score for a row is the sum of products of the row's values with that class's weights. There is no intercept.

For each row, turn its scores into a distribution: the probability of a class is e raised to that class's score, divided by the sum of e raised to every class's score. The loss of one row is minus the natural log of the probability given to its true class. The batch loss is the average over all rows.

Run `steps` rounds of this procedure:
1. With the current weights, find the derivative of the batch loss with respect to each weight. For class `c` and feature `k`, it is the average over rows of (the row's probability for `c`, minus 1 if `c` is the row's true class and 0 otherwise) times the row's value at `k`.
2. Move every weight by `rate` times the negative of its derivative.
3. Recompute the batch loss at the moved weights and append it to the output.

Return the recorded batch losses in order, one per round. Compute each row's distribution so that no intermediate value overflows, even when scores are in the tens of thousands. The tests check only the returned losses, so a solution that overflows is caught through its output.

## Constraints

- `1 <= features.length <= 500`
- `1 <= features[i].length <= 10`, and every row has the same length
- `-1000 <= features[i][k] <= 1000`
- `2 <= classes <= 10`
- `0 <= labels[i] < classes`
- `0 <= steps <= 100`
- `0 <= rate <= 10`
