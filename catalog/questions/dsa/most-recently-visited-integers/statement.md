You are given a list `nums` and read it from left to right. Each value is either a positive integer or `-1`.

Every `-1` asks for an earlier positive integer. Count how many `-1`s have come in a row, including this one, and call that count `k`. The answer is the `k`-th most recent positive integer read so far, where the latest one is the 1st. If fewer than `k` have been read, the answer is `-1`.

A positive integer ends the row of `-1`s, so the next `-1` starts again at `k = 1`. Equal values count separately.

<figure data-figure="question"></figure>

Return the answers for all the `-1`s, in the order they appear. If there are no `-1`s, return an empty list.

## Constraints

- `1 <= nums.length <= 100`
- Each `nums[i]` is `-1`, or an integer from 1 to 100.
