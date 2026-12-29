A painter works along a straight line, one stretch a day. You get a list `intervals`, where `intervals[i] = [start, end]` is the stretch for day `i`. That day covers every position from `start` up to, but not including, `end`.

Days run in the order given. A stretch may overlap earlier ones, or repeat one exactly. A position adds to the count only on the first day that paints it.

Return a list with one number per day: how many positions that day paints that no earlier day has painted. A day that paints nothing new gets `0`.

The picture shows the first example, one row for each day.

<figure data-figure="question"></figure>

## Constraints

- `1 <= intervals.length <= 10^5`
- Each `intervals[i]` has exactly two integers, `start` and `end`
- `0 <= start < end <= 10^9`
