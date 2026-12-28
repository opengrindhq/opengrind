Given a list of integers `nums`, find every subarray whose sum is a power of 2. A subarray is one or more numbers that sit next to each other in the list.

The powers of 2 are 1, 2, 4, 8, and so on. A sum of 0 is not a power of 2, so it does not count.

<figure data-figure="question"></figure>

Write each subarray as `[start, end]`: the positions of its first and last numbers, counting from 0. Return all of them, sorted by `start`, and by `end` when the starts are equal. If there are none, return an empty list.

Numbers can repeat. Two subarrays at different positions are different, even when they hold the same numbers.

## Constraints

- `1 <= nums.length <= 2000`
- `0 <= nums[i] <= 1000`
