Painting a number costs money, and each digit from 1 to 9 has its own cost. `cost[i]` is the cost of painting the digit `i + 1`. The cost of a number is the sum of the costs of its digits. A digit may be used many times, and you pay for it each time.

Paint a number that costs exactly `target`. It may use only the digits 1 to 9, never 0.

Return the largest number you can paint. Return it as a string, because it may have thousands of digits. If no number costs exactly `target`, return `"0"`.

<figure data-figure="question"></figure>

## Constraints

- `cost.length == 9`
- `1 <= cost[i] <= 5000`
- `1 <= target <= 5000`
- Two digits may have the same cost.
