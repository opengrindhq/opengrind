You get a list of clock times. Each one is written as `HH:MM` on a 24-hour clock, from `00:00` to `23:59`.

Return the smallest gap, in minutes, between any two times in the list. The clock wraps around at midnight, so `23:59` and `00:00` are one minute apart.

<figure data-figure="question"></figure>

The times come in any order. The same time can appear more than once, and then the answer is `0`.

## Constraints

- `2 <= time_points.length <= 2 * 10^4`
- `time_points[i]` is a clock time in the format `HH:MM`.
