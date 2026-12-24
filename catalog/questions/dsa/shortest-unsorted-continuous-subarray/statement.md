You are given a list of integers `nums`. Pick one run of neighbouring positions and sort only that run, from smallest to largest. Every other position stays as it is.

After that one sort, the whole list must be in non-decreasing order. Return the length of the shortest run that does this.

<figure data-figure="question"></figure>

Values may repeat, and equal values side by side are in order. If the list is already in non-decreasing order, return `0`.

## Constraints

- `1 <= nums.length <= 10^4`
- `-10^5 <= nums[i] <= 10^5`
