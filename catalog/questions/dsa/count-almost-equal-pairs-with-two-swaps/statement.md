You get an array of positive integers. Two numbers are almost equal when you can make them equal with at most two swap moves in total. A move picks one of the two numbers and swaps two of its digits. Both numbers can change, and the moves can be split between them, so a move on one number is never a move on the other.

A swap never changes how many digits a number is written with, so a swap can leave leading zeros. Those zeros count as zeros in the value of the number.

Count the pairs of positions `i < j` where `nums[i]` and `nums[j]` are almost equal.

## Constraints

- `2 <= nums.length <= 5000`
- `1 <= nums[i] < 10^7`
