We have `n` coins. Coin `i` lands heads with chance `prob[i]`, and each toss is separate from the others.

Given the list `prob` and a whole number `target`, return the chance that heads comes up on exactly `target` of the coins.

A reply counts as correct when it is within 0.00001 of the true chance.

## Constraints

- `1 <= prob.length <= 1000`
- `0 <= prob[i] <= 1`
- `0 <= target <= prob.length`