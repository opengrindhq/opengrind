You are given two lists, `arr1` and `arr2`, of positive whole numbers.

A prefix of a number is what you keep when you take its first one or more digits. So 12 is a prefix of 1234, but 23 is not. Take any number from `arr1` and any number from `arr2` to make a pair. The common prefix of a pair is the longest number that is a prefix of both, and its length is how many digits it has. Two numbers from the same list never form a pair.

Return the largest length of a common prefix over all pairs. If no pair shares a first digit, return 0.

## Constraints

- `1 <= arr1.length, arr2.length <= 5 * 10^4`
- `1 <= arr1[i], arr2[i] <= 10^8`
