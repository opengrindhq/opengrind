You read a stream of values. Each value is either a positive integer or `-1`, which means step back.

Keep every positive integer you have read so far. The newest one comes first.

When you read a `-1`, count how many `-1`s have come in a row, including this one. Call that count `k`. If you have seen at least `k` positive integers, the answer for this `-1` is the `k`-th newest of them, where the newest is the 1st. Otherwise the answer is `-1`.

Return the answers for all the `-1`s, in the order they appear. If there are no `-1`s, return an empty list.

## Constraints

- `1 <= nums.length <= 100`
- Each `nums[i]` is `-1`, or an integer from 1 to 100.
