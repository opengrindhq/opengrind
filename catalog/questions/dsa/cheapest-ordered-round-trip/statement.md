You are planning a round trip. The days are numbered from 0. Flying out on day `i` costs `departure_costs[i]`, and flying back on day `j` costs `return_costs[j]`. Both lists have one entry for each day.

Pick a departure day `i` and a return day `j` with `i < j`. You can't leave and come back on the same day. The trip costs `departure_costs[i] + return_costs[j]`.

<figure data-figure="question"></figure>

Return the smallest cost of any such trip. If there are fewer than two days, no trip is possible, so return `-1`.

## Constraints

- `0 <= departure_costs.length <= 10^5`
- `return_costs.length == departure_costs.length`
- `0 <= departure_costs[i] <= 10^6`
- `0 <= return_costs[i] <= 10^6`
- Every cost is an integer, and costs can repeat.
