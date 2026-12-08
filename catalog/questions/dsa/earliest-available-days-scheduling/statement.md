A calendar runs from day 1 to the last day listed in `occupied`. Each number in `occupied` is a blocked day, and the same day may be listed more than once.

Book `m` days: the first `m` days that are not blocked get a booking.

Return one string with a token for every day from day 1 to the last day, joined by single spaces. A booked day shows `X`. Every other day shows its number. If there are fewer than `m` unblocked days in the calendar, return `No schedule`.

## Constraints

- `1 <= occupied.length <= 10^5`
- `1 <= occupied[i] <= 10^5`
- `0 <= m <= 10^5`
