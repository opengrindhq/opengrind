Treat the list `nums` as a ring: the value after the last one is the first one. For every position, find the first value strictly greater than the value there, searching forward from that position and wrapping around the ring if needed. Return these answers in position order. If no strictly greater value exists anywhere in the ring, the answer for that position is `-1`.

## Constraints

- `1 <= nums.length <= 10^4`
- `-10^9 <= nums[i] <= 10^9`
