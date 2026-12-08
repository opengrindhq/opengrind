Each row of `venue_tallies` is one count for one venue: how many times a kind of event was recorded there. `venue_id` is the venue, which is a business. `tally_kind` is the kind, such as 'bookings', 'complaints' or 'events'. `tally_count` is a whole number of zero or more. A venue has at most one row for each kind, and it may have no row for some kinds. No column is ever NULL.

Each kind has its own average: the average of `tally_count` over all rows of that kind in the table. Rows of other kinds do not change it. Averages are not rounded. A venue is above average on a kind when its row for that kind has a `tally_count` strictly greater than that kind's average. A count equal to the average is not above it.

Return the `venue_id` of every venue that is above average on at least two kinds. A venue above average on exactly one kind is not returned. Each venue appears at most once. If the table is empty, return no rows.

## Output

One column, `venue_id`, with one row for each qualifying venue, in ascending order of `venue_id`.
