Given two whole numbers `n` and `k`, count the ways to split `n` into `k` groups whose sizes never decrease from one group to the next. Every group has at least one item, and the sizes add up to `n`.

The items are identical, so only the list of group sizes, read in order, matters. Two ways are different when their size lists differ at some position. Return the count modulo `1000000007`.

## Constraints

- `1 <= k <= n <= 1000`
