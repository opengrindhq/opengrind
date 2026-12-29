You are given a list `nums` of `n` whole numbers and a whole number `k`. One operation adds 1 to a single number in `nums`. You may use as many operations as you like, on any of the numbers.

A list is good when every run of three neighbors contains a number that is `k` or more. Longer runs then hold one too, because each of them contains a run of three.

<figure data-figure="question"></figure>

Return the fewest operations needed to make `nums` good. If it is good already, return 0.

## Constraints

- `3 <= n == nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= k <= 10^9`
