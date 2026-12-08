You have a circular array `nums` of integers, none of them zero. Each value says how far to jump from its index. A positive value jumps that many steps forward, and a negative value jumps that many steps backward. Going past the last index wraps round to the first, and going before the first wraps round to the last.

Start at any index and keep jumping. Once you land on an index you have already been on, the indices you visited from your first visit there until you are back on it form a loop. A loop counts only if every index in it jumps the same way, all forward or all backward, and the loop has more than one index.

Return `true` if the array has such a loop, and `false` otherwise.

## Constraints

- `1 <= nums.length <= 5000`
- `-1000 <= nums[i] <= 1000`
- `nums[i] != 0`
