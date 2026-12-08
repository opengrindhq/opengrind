You have an array `nums` of positive integers. You may repeat this move as often as you like: pick a position, choose any positive integer `x`, pay the distance between the value currently there and `x`, and write `x` into that position.

A palindrome is a positive integer that reads the same backwards, such as 77 or 818. The goal is to make every value in the array equal to one shared palindrome, and that shared value must be less than 10^9.

Return the least total payment that does this.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
