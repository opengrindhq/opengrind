A manager logs the hours each employee works per day, as the list `hours`, one value per day. A day counts as tiring when the hours are above 8. Every other day is restful.

A stretch of consecutive days is called an interval. An interval is good (also called well-performing) when its tiring days outnumber its restful days.

Give back the number of days in the longest good interval, or `0` if no interval is good.

## Constraints

- `1 <= hours.length <= 10^4`
- `0 <= hours[i] <= 16`
