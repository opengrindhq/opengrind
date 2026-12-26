You are given an integer array `nums`. Make moves until all its numbers are equal.

Each move does this:

1. Find the largest value in the array. If several numbers hold it, take the leftmost one.
2. Find the next value below it: the largest value in the array that is smaller.
3. Lower the number you took to that next value.

Return how many moves it takes. If the numbers are all equal from the start, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 5 * 10^4`
- `1 <= nums[i] <= 5 * 10^4`
