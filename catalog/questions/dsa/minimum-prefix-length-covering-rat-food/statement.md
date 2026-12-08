You are given two integers `r` and `unit`, and an array `arr` of non-negative integers. Let the target be `r * unit`.

Read `arr` from the first position onward, adding one position at a time to a total. Return how many positions you read when the total first reaches the target. The answer is a count, so the first position counts as 1.

Return 0 if the total of the whole array never reaches the target. Return -1 if `arr` is empty.

## Constraints
- `1 <= r <= 10^5`
- `1 <= unit <= 10^4`
- `0 <= arr.length <= 10^5`
- `0 <= arr[i] <= 10^4`
