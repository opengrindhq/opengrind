Given an integer array `nums`, find its longest arithmetic subarray and return the length.

A subarray is a part of the array with no values skipped. It is arithmetic when it has at least two values and the difference from each value to the next is the same. That difference can be positive, zero or negative, and its sign matters: going up by 3 is not the same as going down by 3.

<figure data-figure="question"></figure>

Any two neighbours are arithmetic on their own, so the answer is always at least `2`.

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
