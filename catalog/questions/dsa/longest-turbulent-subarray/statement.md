Given an array of integers, find the length of the longest run of neighbouring elements in which the array keeps rising and falling in turn.

A run of one element always counts. A run of two counts when its two elements differ. In a longer run, each step must go the opposite way to the step before it, so a rise is always followed by a fall, and a fall by a rise. Two equal neighbours can never sit in the same run of two or more.

## Constraints

- `1 <= arr.length <= 4 * 10^4`
- `0 <= arr[i] <= 10^9`
