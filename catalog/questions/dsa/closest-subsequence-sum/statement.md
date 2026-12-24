You are given a list of integers `nums` and an integer `goal`. A subsequence is what is left after you remove some of the numbers, possibly none and possibly all. Its sum is the total of the numbers left, and an empty subsequence has sum 0.

Find a subsequence whose sum is as close to `goal` as possible. Return how far that sum is from `goal`, as an absolute difference.

<figure data-figure="question"></figure>

Numbers may repeat, and each copy is kept or removed on its own.

## Constraints

- `1 <= nums.length <= 40`
- `-10^7 <= nums[i] <= 10^7`
- `-10^9 <= goal <= 10^9`
