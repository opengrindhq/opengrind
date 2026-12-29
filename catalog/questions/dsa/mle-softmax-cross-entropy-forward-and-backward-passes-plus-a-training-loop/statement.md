Train a small classifier and report how its loss changes.

Row `i` of `features` is one example, and `labels[i]` is its true class, from `0` to `classes - 1`. The model has one weight for each class and each feature. Every weight starts at 0.

**Scores.** A class's score for a row is the sum of each value in the row times that class's weight for it. Nothing else is added.

**Shares.** A class's share of a row is e to the power of its score, divided by the sum of e to the power of every class's score. The shares of a row add up to 1.

**Loss.** A row's loss is minus the natural log of its true class's share. The batch loss is the average over all rows.

Run `steps` rounds. In each round:

1. With the current weights, find the derivative of the batch loss for every weight. For class `c` and feature `k`, it is the average over all rows of `(share of c - t) * features[i][k]`. Here `t` is 1 if `c` is the row's true class, and 0 otherwise.
2. Subtract `rate` times its derivative from every weight, all at once.
3. Work out the batch loss at the new weights and record it.

Return the recorded losses in order, one per round. If `steps` is 0, return an empty list.

Scores can go past 100,000, and your code must still return the right losses. Each loss may be off by one part in a million, or by 0.000000001 when it is close to 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= features.length <= 500`
- `1 <= features[i].length <= 10`, and every row has the same length
- `-1000 <= features[i][k] <= 1000`
- `labels.length == features.length`
- `2 <= classes <= 10`
- `0 <= labels[i] < classes`
- `0 <= steps <= 100`
- `0 <= rate <= 10`
