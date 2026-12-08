You are given an array of positive integers `nums`. The set bits of a number are the 1 digits in its binary form.

You may pick a pair of neighbouring elements and trade them, but only when both hold an identical count of set bits. Repeat this as often as you like, including not at all.

Return `true` if the array can be put in ascending order this way, and `false` otherwise. Equal values may sit side by side in ascending order.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 2^8`
