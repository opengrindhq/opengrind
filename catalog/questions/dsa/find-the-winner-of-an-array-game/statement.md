You are given an array of distinct integers `arr` and an integer `k`.

A contest is played using the elements of `arr`. In each round, the two values at the front—index 0 and index 1—face each other. The greater value wins and stays at index 0, while the lesser value is sent to the very end of the array. The contest finishes as soon as any single number wins `k` rounds in a row.

Find and return the number that wins the contest. Note that `k` may be much larger than the length of `arr`; the contest still ends, because the number that wins it keeps its place at the front.

## Constraints

- `2 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^6`
- All integers in `arr` are distinct.
- `1 <= k <= 10^9`
