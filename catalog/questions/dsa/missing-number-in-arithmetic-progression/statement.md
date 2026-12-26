You get `arr`, a list of integers in increasing order. It was made from an arithmetic progression: a list where each value is the one before it plus the same fixed step. Then one value was removed.

The removed value was not the first or the last. Return it.

<figure data-figure="question"></figure>

If `arr` has N values, the full progression had N + 1. Your solution should run in O(log N) time. The tests check only the returned value, not the running time.

## Constraints

- `3 <= arr.length <= 10^4`
- `-10^9 <= arr[i] <= 10^9`
- `arr` is in increasing order, and its values are distinct.
- Exactly one value of the progression is missing, and it is neither the first nor the last.
