A strictly increasing list `arr` holds some positive whole numbers. Every positive whole number that is not in the list is missing. Counting up from 1, the missing numbers form a sequence: the first one, the second one, and so on.

Given `arr` and a number `k`, return the `k`-th missing positive number.

## Constraints

- `1 <= arr.length <= 1000`
- `1 <= arr[i] <= 1000`
- `1 <= k <= 1000`
- `arr[i] < arr[i + 1]` for every valid `i`
