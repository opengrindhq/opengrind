You are given an array of integers `nums`, a positive integer `limit` and an integer `goal`. Every value in `nums` is between `-limit` and `limit`.

You may append new integers to the array. Each new one must also be between `-limit` and `limit`, and values may repeat.

Return the fewest integers you must append so that the whole array adds up to `goal`. If it already does, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= limit <= 10^6`
- `-limit <= nums[i] <= limit`
- `-10^9 <= goal <= 10^9`
