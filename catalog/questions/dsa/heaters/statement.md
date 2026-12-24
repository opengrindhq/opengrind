Houses and heaters stand on a straight road. `houses[i]` is the position of house `i`, and `heaters[j]` is the position of heater `j`. Neither list is in any particular order, and positions can repeat.

Every heater has the same radius `r`. A house is warm when at least one heater is at a distance of `r` or less.

<figure data-figure="question"></figure>

Return the smallest radius `r` that keeps every house warm. It is `0` when every house stands on a heater.

## Constraints

- `1 <= houses.length, heaters.length <= 3 * 10^4`
- `1 <= houses[i], heaters[j] <= 10^9`
