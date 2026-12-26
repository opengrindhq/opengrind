You are given a list of integers, `arr`.

Remove the smallest 5% of its values and the largest 5% of its values. Each 5% is counted from the length of the original list. A repeated value counts once for each copy, so removing one copy leaves the others.

Return the mean of the values that are left: their total divided by how many there are. An answer within 10^-5 of the true mean counts as correct.

<figure data-figure="question"></figure>

## Constraints

- `20 <= arr.length <= 1000`
- `arr.length` is a multiple of 20.
- `0 <= arr[i] <= 10^5`
