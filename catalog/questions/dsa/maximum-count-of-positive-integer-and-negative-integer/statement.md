You get `nums`, a list of integers sorted from smallest to largest. Count the values above zero and the values below zero. Return the larger of those two counts. If they are equal, return that count.

<figure data-figure="question"></figure>

Zero is neither positive nor negative, so zeros are never counted.

Aim for O(log(n)) time, where n is the length of `nums`.

## Constraints

- `1 <= nums.length <= 2000`
- `-2000 <= nums[i] <= 2000`
- `nums` is sorted in non-decreasing order.
