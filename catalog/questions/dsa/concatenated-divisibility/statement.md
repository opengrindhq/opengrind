You get a list of positive integers, `nums`, and a positive integer `k`.

Put all the numbers in some order and write their digits one after another, to make one long number. The order is good if `k` divides that long number.

<figure data-figure="question"></figure>

Return the good order that comes first when orders are compared one number at a time, as integers. So an order that starts with 2 comes before one that starts with 10. Use each number exactly once, even when values repeat. If no order is good, return an empty list.

## Constraints

- `1 <= nums.length <= 10`
- `1 <= nums[i] <= 1000`
- `1 <= k <= 100`
