You are given an array of integers `nums` and an integer `k`. Return the kth largest value in the array.

Count from the largest value down: the largest is in place 1, the next is in place 2, and so on. Each copy of a repeated value takes a place of its own.

<figure data-figure="question"></figure>

In the picture, the two 9s take places 1 and 2, so place 3 belongs to 7.

## Constraints

- `1 <= k <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
