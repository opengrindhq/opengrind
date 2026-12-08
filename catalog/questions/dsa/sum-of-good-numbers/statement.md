You get an integer array `nums` and an integer `k`.

Call the value at position `i` a winner when it beats the value `k` places to its left and also the value `k` places to its right. Beating means being strictly larger. A side that falls off the array is skipped, so it cannot stop a winner. A value with both sides off the array is a winner as well.

Return the total of all the winners.

## Constraints

- `2 <= nums.length <= 100`
- `1 <= nums[i] <= 1000`
- `1 <= k <= floor(nums.length / 2)`
