You have a list `nums` of `n` positive integers and a target `m`. You want to cut the list into single values, one cut at a time.

Each cut takes one piece with at least two values and divides it into a left part and a right part. The order of the values never changes, and no part is empty. A cut is allowed only when **each** of its two parts is acceptable:

- the part holds a single value, or
- the values in the part add up to at least `m`.

The whole list you start with doesn't have to reach `m`.

<figure data-figure="question"></figure>

Return `true` if allowed cuts can turn the list into pieces of one value each, and `false` otherwise. A list that already holds one value needs no cuts, so its answer is `true`.

## Constraints

- `1 <= n <= 100`, where `n` is the length of `nums`
- `1 <= nums[i] <= 100`
- `1 <= m <= 200`
