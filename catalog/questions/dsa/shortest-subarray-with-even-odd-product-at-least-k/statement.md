You are given a list of whole numbers `nums` and a whole number `k`.

A subarray is a run of consecutive numbers taken from `nums`. For each subarray, count its even numbers (0 counts as even) and its odd numbers, then multiply the two counts. The result is the subarray's score.

Return the length of the shortest subarray whose score is at least `k`. If no subarray reaches `k`, return -1.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `1 <= k <= 10^9`
