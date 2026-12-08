You are given a list `nums` holding N whole numbers. Pick some of them, keeping their relative order, and skip the rest as you like. Every two neighbours in your pick must have a decimal digit that appears in both of them. Report how many numbers the largest such pick contains. A pick of one number is allowed.

Two numbers count as linked when the decimal writing of each contains a common digit character. Equal numbers are always linked.

Return the size of the largest valid pick.

## Constraints

- `1 <= N <= 10^5`
- `1 <= nums[i] <= 10^9`
