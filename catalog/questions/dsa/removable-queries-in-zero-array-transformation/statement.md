You are given an integer array `nums` and a list `queries`. Each query is a pair `[l, r]` that covers the indexes from `l` to `r`, both included.

Each query can be used at most once. When you use one, you choose for each index it covers whether that value goes down by 1 or stays the same.

You want to turn `nums` into a zero array, where every value is 0. Return the largest number of queries you can remove so that the ones left can still do it. If even all the queries together can't do it, return `-1`.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^5`
- `1 <= queries.length <= 10^5`
- Each query is `[l, r]` with `0 <= l <= r < nums.length`
- The same query can appear more than once.
