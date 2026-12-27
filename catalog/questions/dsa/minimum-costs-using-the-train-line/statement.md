Two train routes, regular and express, run past the same stops, numbered 0 to `n`. You start at stop 0 on the regular route.

- `regular[i]` is the fare from stop `i` to stop `i + 1` on the regular route.
- `express[i]` is the fare for the same stretch on the express route.
- `express_cost` is the fee for switching from regular to express. You pay it every time you make that switch, at any stop, including stop 0.

Switching from express back to regular is free. Staying on express costs only the fares.

<figure data-figure="question"></figure>

Return an array of `n + 1` integers. The value at index `i` is the least total cost to reach stop `i`, arriving on either route. The value for stop 0 is 0.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of both `regular` and `express`
- `1 <= regular[i], express[i] <= 10^4`
- `0 <= express_cost <= 10^4`
