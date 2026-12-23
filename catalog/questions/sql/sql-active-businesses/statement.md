Each row of `venue_tallies` is one count for one venue. `venue_id` is the venue, which is a business. `tally_kind` says what was counted, such as 'bookings', 'complaints' or 'events'. `tally_count` is how many of them the venue had, a whole number of zero or more. No column is ever NULL.

A venue has at most one row for each kind, and it may have no row for some kinds.

- A kind's average is the mean of `tally_count` over all rows of that kind. It is not rounded.
- A venue is above average on a kind when its `tally_count` for that kind is strictly greater than the kind's average.

Return every venue that is above average on at least two kinds. If no venue qualifies, return no rows.

## Output

One column, `venue_id`. One row for each returned venue, ordered by `venue_id` ascending.
