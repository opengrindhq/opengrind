You have a list `nums` of `n` positive integers and a target number `m`. You may cut the list into smaller pieces, one cut at a time. Each cut takes one existing piece that has at least two values and divides it into a left part and a right part.

A piece is acceptable when it holds a single value, or when the sum of its values is at least `m`. A cut is allowed only when both parts it creates are acceptable.

Decide whether the list can be cut, through a sequence of allowed cuts, until every piece holds exactly one value. Return `true` if it can, and `false` otherwise.

## Constraints

- `1 <= n <= 100`, where `n` is the length of `nums`
- `1 <= nums[i] <= 100`
- `1 <= m <= 200`
