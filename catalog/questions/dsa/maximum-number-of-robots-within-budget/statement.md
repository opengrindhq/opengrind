There are `n` robots in a row, numbered from 0. Robot `i` costs `charge_times[i]` to charge and `running_costs[i]` to run.

A block is one or more robots that stand next to each other, with none skipped. A block of `k` robots costs:

- the largest charge time in the block, plus
- `k` times the sum of the running costs in the block.

A block fits when its cost is at most `budget`. Return the number of robots in the longest block that fits. Return 0 if not even one robot fits.

The picture shows the fourth example. Robots 0 and 1 together cost 9 + 2 × (2 + 1) = 15, so that block fits.

<figure data-figure="question"></figure>

## Constraints

- `charge_times.length == running_costs.length == n`
- `1 <= n <= 5 * 10^4`
- `1 <= charge_times[i], running_costs[i] <= 10^5`
- `1 <= budget <= 10^15`
