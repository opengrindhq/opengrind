You are given `nums`, a list that holds each integer from 0 to `nums.length - 1` exactly once, in some order.

A move picks two positions and exchanges the values sitting there. A move is allowed only when the two values, combined with bitwise AND, give exactly `k`. Pick one `k` for the whole process. You may make as many allowed moves as you like, but every one of them must use that same `k`.

Find the biggest non-negative integer `k` that lets you reach the order where position `i` holds the value `i` for every position. If the list is already in that order, the answer is `0`.

## Constraints

- `1 <= nums.length <= 10^5`
- `nums` holds each integer from `0` to `nums.length - 1` exactly once
