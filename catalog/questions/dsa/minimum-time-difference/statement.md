You get a list of clock times. Each one is written as `HH:MM` on a 24-hour clock, from `00:00` up to `23:59`.

Find the smallest gap, in minutes, between any two of the times in the list, and return it. The clock wraps around at midnight, so `23:59` and `00:00` are one minute apart.

## Constraints

- `2 <= time_points.length <= 2 * 10^4`
- `time_points[i]` is a clock time in the format `HH:MM`.
