You are given a list of integers. Pick one run of neighbouring positions and sort only that run, from smallest to largest, leaving every other position as it is. You want the run to be as short as possible while the whole list is in non-decreasing order after that single sort.

Return the length of that shortest run. If the list is already in non-decreasing order, return `0`.

## Constraints

- `1 <= nums.length <= 10^4`
- `-10^5 <= nums[i] <= 10^5`
