There are `n` robots in a row, numbered from zero. Robot `i` costs `charge_times[i]` to charge and `running_costs[i]` to run.

A run is a block of consecutive robots. Running a block of `k` robots costs the largest charge time in the block, plus `k` times the sum of the running costs in the block.

Return the largest number of consecutive robots that can be run without the cost going over `budget`. Return 0 if not even one robot fits within the budget.

## Constraints

- `charge_times.length == running_costs.length == n`
- `1 <= n <= 5 * 10^4`
- `1 <= charge_times[i], running_costs[i] <= 10^5`
- `1 <= budget <= 10^15`
