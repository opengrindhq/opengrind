You are given a list `values` of whole numbers. The gap between two entries is the larger one minus the smaller one. Two equal entries have a gap of 0.

The low score is the smallest gap between any two entries. The high score is the largest gap between any two entries. The score of the list is the low score plus the high score.

<figure data-figure="question"></figure>

Change exactly two entries of the list. Each new value can be any whole number, including one already in the list. Return the least score the list can have after the two changes.

## Constraints

- `3 <= values.length <= 10^5`
- `1 <= values[i] <= 10^9`
