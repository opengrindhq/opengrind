Every digit from 1 to 9 has a painting cost. `cost[i]` is the cost of painting the digit `i + 1`. Painting a number costs the sum of the costs of its digits, counting a digit again each time it appears.

You want to paint a whole number made only of digits from 1 to 9, so that its total painting cost is exactly `target`.

Return the largest whole number you can paint this way. Give it as a string, because it may have thousands of digits. If no such number can be painted, return `"0"`.

## Constraints

- `cost.length == 9`
- `1 <= cost[i] <= 5000`
- `1 <= target <= 5000`
