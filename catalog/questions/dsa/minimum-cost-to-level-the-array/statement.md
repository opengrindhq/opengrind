You have an array of integers `nums`, where values can repeat, and two prices, `cost1` and `cost2`. One move is either of these:

- Pick one index and add 1 to its value. This costs `cost1`.
- Pick two different indices and add 1 to each of their values. This costs `cost2`.

You may make any number of moves. Values only go up, and they may go past the largest value you started with.

<figure data-figure="question"></figure>

Find the least total cost that makes all the values equal. If they already are, it is 0. The total can be huge, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
- `1 <= cost1 <= 10^6`
- `1 <= cost2 <= 10^6`
