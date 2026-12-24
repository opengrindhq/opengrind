You are given two bounds, `lower` and `upper`, and a list `nums` of distinct integers in increasing order. Every number in `nums` lies between the bounds, which are both included. The list may be empty.

An integer from `lower` to `upper` is missing if it is not in `nums`. Return the fewest ranges that together cover every missing integer and nothing else.

Write each range as `[start, end]`, with both ends included. A missing integer `x` with no missing neighbour is written as `[x, x]`. Return the ranges in increasing order. If nothing is missing, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `-10^9 <= lower <= upper <= 10^9`
- `0 <= nums.length <= 100`
- `lower <= nums[i] <= upper`
- All values in `nums` are distinct, and `nums` is in increasing order.
