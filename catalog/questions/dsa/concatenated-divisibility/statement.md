You get a list of positive integers, `nums`, and a positive integer `k`.

Put every number in `nums` into one order. Write the decimal form of each number in that order, one after another, to make one long number. The order is good if that long number is divisible by `k`.

Return the good order that comes first when two orders are compared one number at a time, as integers. Each number must be used exactly once, even when values repeat. If no order is good, return an empty list.

## Constraints

- `1 <= nums.length <= 10`
- `1 <= nums[i] <= 1000`
- `1 <= k <= 100`
