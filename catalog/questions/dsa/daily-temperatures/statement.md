You are given a list of daily temperature readings, one per day, in order.

For each day, count how many days you must wait until a strictly warmer reading appears. A reading equal to the current one does not count as warmer. If no warmer day ever comes, the count for that day is 0.

Return one count for each day, in the same order as the readings.

## Constraints

- `1 <= temperatures.length <= 10^5`
- `30 <= temperatures[i] <= 100`
