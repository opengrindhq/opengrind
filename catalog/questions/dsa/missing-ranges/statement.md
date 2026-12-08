You are given two bounds, `lower` and `upper`, and a list `nums` of distinct integers in increasing order. Every number in `nums` lies between the two bounds, both included.

Picture every integer from `lower` to `upper`. The ones that do not appear in `nums` are the gaps you must report.

Group those gaps into as few ranges as possible. Each range is written as `[start, end]`, with both ends included, so a single gap number `x` is written as `[x, x]`. Return the ranges in increasing order. If every number in the bounds appears in `nums`, return an empty list.

## Constraints

- `-10^9 <= lower <= upper <= 10^9`
- `0 <= nums.length <= 100`
- `lower <= nums[i] <= upper`
- All values in `nums` are distinct, and `nums` is in increasing order.
