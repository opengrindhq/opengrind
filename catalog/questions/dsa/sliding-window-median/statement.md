You are given a list of integers `nums` and a window size `k`. Picture a frame that covers exactly `k` neighbouring numbers. It begins with its left edge on the first number and slides one place right per step, until its right edge rests on the final number.

For every placement of the frame, compute the median of the numbers it covers. Sort those numbers: an odd count has one middle value, which is the median. An even count has two middle values, and the median is their average.

Return all the medians, ordered from the first placement to the last. Answers within 10^-5 of the true value are accepted.

## Constraints

- `1 <= k <= nums.length <= 10^5`
- `-2^31 <= nums[i] <= 2^31 - 1`
