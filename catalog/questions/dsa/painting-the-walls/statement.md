You have a row of walls to paint and two painters.

- The paid painter takes `time[i]` units of time to paint wall `i`, and charges `cost[i]` for it.
- The free painter paints any wall in 1 unit of time and charges nothing, but can work only while the paid painter is busy.

Each painter works on one wall at a time. You choose which walls the paid painter takes.

<figure data-figure="question"></figure>

Return the least you can pay to get every wall painted.

## Constraints

- `1 <= cost.length <= 500`
- `time.length == cost.length`
- `1 <= cost[i] <= 10^6`
- `1 <= time[i] <= 500`
