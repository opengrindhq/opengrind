You have an array `nums` of positive integers, indexed from 0. One move picks two neighbouring positions `i` and `i + 1`, then replaces the value at one of those two positions with the gcd of the two values. The gcd of two numbers is the largest number that divides both of them.

Moves can be repeated as often as you like. Return the fewest moves needed to make every value in the array equal to 1. If that can't be done, return -1.

## Constraints

- `2 <= nums.length <= 50`
- `1 <= nums[i] <= 10^6`
