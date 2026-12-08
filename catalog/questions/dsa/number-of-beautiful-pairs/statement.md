You get a list of positive integers, `nums`. Pick two positions `i` and `j` with `i` before `j`. The pair counts when the leading digit of the earlier number and the final digit of the later number share no factor other than 1. The digit 1 shares no factor other than 1 with any digit.

Return how many pairs count.

## Constraints

- `2 <= nums.length <= 100`
- `1 <= nums[i] <= 9999`
- `nums[i] % 10 != 0`
