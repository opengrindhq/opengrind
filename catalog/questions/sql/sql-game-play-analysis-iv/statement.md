A choir records every check-in at its rehearsals. Each row of `choir_checkins` is one check-in. `member_id` is the member who checked in, and `checkin_on` is the day, as text such as '2026-02-01'. A member can check in more than once on the same day, and each check-in is its own row. Neither column is ever NULL.

A member's first day is the earliest `checkin_on` of that member. Take every member who has at least one check-in. Some of them checked in again on the calendar day right after their first day. A member who checked in only on the first day, or who came back two or more days later but not the next day, does not count.

Return one number: the count of members who checked in again on the calendar day right after their first day, divided by the count of all members who have at least one check-in, rounded to two decimal places. Halves are rounded away from zero. If the table is empty, the one row holds NULL.

## Output

One row with one column, `next_day_share`. The rows can come in any order.
