You are given a list of whole numbers `nums` and a whole number `k`. Values may repeat.

A subarray is one or more numbers that sit next to each other in `nums`. Its score is the count of its even numbers times the count of its odd numbers. 0 counts as even.

Return the length of the shortest subarray whose score is at least `k`. If no subarray reaches `k`, return -1.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `1 <= k <= 10^9`
