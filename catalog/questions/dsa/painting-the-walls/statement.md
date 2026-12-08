A row of walls needs painting, and two painters are available.

The paid painter charges for each wall it paints. Wall i costs cost[i] and takes time[i] units of time to paint. The paid painter works on one wall at a time.

The free painter charges nothing, and paints any wall in exactly 1 unit of time. It works on one wall at a time too, but only while the paid painter is busy. It can never work when the paid painter is idle.

Each wall is painted by exactly one of the two painters. Return the least total amount the paid painter must charge so that every wall is painted.

## Constraints

- 1 <= cost.length <= 500
- cost.length == time.length
- 1 <= cost[i] <= 10^6
- 1 <= time[i] <= 500
