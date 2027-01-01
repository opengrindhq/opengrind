You are given a list `occupied` of blocked days and a number of bookings `m`. The calendar runs from day 1 to the largest day in `occupied`. The list is in no particular order, and the same day may be listed more than once.

Book the first `m` days that are not blocked.

Return one string with a token for every day of the calendar, in order, joined by single spaces. A booked day shows `X`. Every other day, blocked or free, shows its number. If the calendar has fewer than `m` unblocked days, return `No schedule` instead.

<figure data-figure="question"></figure>

## Constraints

- `1 <= occupied.length <= 10^5`
- `1 <= occupied[i] <= 10^5`
- `0 <= m <= 10^5`
