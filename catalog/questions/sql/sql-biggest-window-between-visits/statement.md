A dance studio logs each visit by a member. Each row of `studio_sessions` is one visit. `member_id` is the member who came in, and `visited_on` is the day of the visit, as text such as '2026-01-05'. Neither column is ever NULL. A member can come in more than once on the same day, and can come in on many days.

For each member, look at the days they came in. Count each day once, even when they came in several times that day. The gap between two consecutive visit days is the number of calendar days from the earlier day to the later one. The last visit day also gives a gap: the number of calendar days from that day to 30 June 2026.

Only visits on or before 30 June 2026 count. Visits dated after 30 June 2026 are ignored. A member with no visit on or before 30 June 2026 is not reported.

For each reported member, give the longest of their gaps, as a whole number of days. A member who came in on one day only has one gap, from that day to 30 June 2026. A visit on 30 June 2026 itself gives a gap of 0 days.

## Output

Two columns: `member_id` and `longest_gap_days`. One row for each reported member, in ascending order of `member_id`. Each member appears once.
