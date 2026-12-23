A dance studio logs its visits. Each row of `studio_sessions` is one visit: `member_id` is the member who came in, and `visited_on` is the day, as text such as '2026-01-05'. Neither column is ever NULL.

For each member, find the longest gap between visit days.

- A member can come in more than once on a day. That is still one visit day.
- The gap from a visit day to the member's next visit day is the number of calendar days from the first to the second.
- The last visit day has a gap too: the number of calendar days from it to 30 June 2026. For a visit on 30 June 2026 itself, that is 0.
- Ignore visits after 30 June 2026. A member with no other visits is not reported.

## Output

Two columns: `member_id` and `longest_gap_days`, a whole number. One row for each reported member, in ascending order of `member_id`.
