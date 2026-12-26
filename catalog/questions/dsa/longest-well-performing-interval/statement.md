You are given a list of integers `hours`, where `hours[i]` is the number of hours worked on one day. The days are in order.

A day is tiring if it has more than 8 hours. An interval is one or more days in a row. It is well-performing, or good for short, if it has more tiring days than days that are not tiring.

<figure data-figure="question"></figure>

Return the number of days in the longest good interval. If there is none, return 0.

## Constraints

- `1 <= hours.length <= 10^4`
- `0 <= hours[i] <= 16`
