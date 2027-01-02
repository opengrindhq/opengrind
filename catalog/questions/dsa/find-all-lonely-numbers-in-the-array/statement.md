You are given an array of integers, `nums`, in no particular order. Values can repeat.

A number is lonely when both of these hold:

- It appears exactly once in `nums`.
- The number one below it and the number one above it do not appear anywhere in `nums`.

<figure data-figure="question"></figure>

Return every lonely number, in any order. If there are none, return an empty array.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^6`
