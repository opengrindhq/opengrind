You are planning a round trip over a run of days numbered from 0. Flying out on day `i` costs `departure_costs[i]`, and flying back on day `j` costs `return_costs[j]`. Both lists have the same length, one entry per day.

Pick a departure day `i` and a return day `j` with `i < j`: the return must come on a strictly later day, so leaving and coming back on the same day is not allowed. The trip costs `departure_costs[i] + return_costs[j]`.

Return the smallest cost of any such trip. If there are fewer than two days, no trip is possible: return `-1`.

## Constraints

- `0 <= departure_costs.length <= 10^5`
- `return_costs.length == departure_costs.length`
- `0 <= departure_costs[i] <= 10^6`
- `0 <= return_costs[i] <= 10^6`
