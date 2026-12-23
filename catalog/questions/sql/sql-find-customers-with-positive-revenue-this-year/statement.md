A club keeps the table `club_yearly_spend`, with one row for each member and year. `revenue` is the money in pounds that the member brought in that year.

- `revenue` can be zero. It is negative when the member's refunds were bigger than their sales.
- A member may have no row for some years, but never has two rows for the same year.
- No column is ever `NULL`.

Return the id of every member whose revenue in 2025 is strictly greater than zero. Other years do not count.

## Output

One column, `member_id`, with one row for each member who qualifies. Sort by `member_id`, smallest first.
