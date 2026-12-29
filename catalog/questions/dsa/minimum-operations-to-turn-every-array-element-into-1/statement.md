You have an array `nums` of positive integers. The gcd of two numbers is the largest number that divides both of them.

One move picks two neighbouring positions `i` and `i + 1`. It replaces the value at one of those two positions with the gcd of the two values. The other value stays as it is.

<figure data-figure="question"></figure>

You can make as many moves as you like, and pick the same positions again. Return the fewest moves that make every value in the array equal to 1. If that can't be done, return -1.

## Constraints

- `2 <= nums.length <= 50`
- `1 <= nums[i] <= 10^6`
- Values may repeat.
