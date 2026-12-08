You have a pile of numbers given as the list `nums`, where `nums[0]` is the top. You must make exactly `k` moves. In each move you may do one of these:

- If the pile is not empty, take the top number off and set it aside.
- If you have set some numbers aside, put any one of them back on top of the pile.

Return the largest number that can be on top of the pile after exactly `k` moves. If no sequence of moves leaves the pile non-empty, return `-1`.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= k <= 10^9`
