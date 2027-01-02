You have `days` days and start at elevation 0. On each day you do one of three things: ascend exactly `up` metres, descend exactly `down` metres, or stay where you are.

After the last day you must be back at elevation 0.

<figure data-figure="question"></figure>

Return the largest total number of metres you can ascend over all the days. If you can't ascend at all and still get back, return 0.

## Constraints

- `1 <= days <= 10^5`
- `1 <= up <= 10^4`
- `1 <= down <= 10^4`
