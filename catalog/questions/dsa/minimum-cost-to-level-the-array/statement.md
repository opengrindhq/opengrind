You have an array `nums` and two prices, `cost1` and `cost2`. Each move is one of these:

- Pick one index and add 1 to its value. This costs `cost1`.
- Pick two different indices and add 1 to each of their values. This costs `cost2`.

Values only go up. Return the least total cost needed to make every value in the array equal. The total may be huge, so give it modulo `10^9 + 7`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
- `1 <= cost1 <= 10^6`
- `1 <= cost2 <= 10^6`
