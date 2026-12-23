You are given a list of integers `nums` and two integers, `min_k` and `max_k`.

A run is one or more values that sit next to each other in `nums`. All of `nums` is a run too. Count the runs whose smallest value is exactly `min_k` and whose largest value is exactly `max_k`, and return that count.

<figure data-figure="question"></figure>

Count by position: two runs that start or end at different places count as two, even when their values are the same.

If no run fits, return `0`. That is always so when `min_k` is bigger than `max_k`, which the input allows.

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i], min_k, max_k <= 10^6`
