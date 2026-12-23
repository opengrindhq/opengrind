A choir keeps one row in `choir_checkins` for each check-in at its rehearsals. `member_id` is the member, and `checkin_on` is the day, as text such as '2026-02-01'. A member can check in several times on one day, and each check-in is its own row. Neither column is ever NULL.

A member's first day is their earliest `checkin_on`. A member returned if they also checked in on the calendar day right after their first day. Coming back only on a later day does not count.

Find the share of members who returned: the number of members who returned, divided by the number of all members in the table. Count a member at most once in each number, however many check-ins they have. Round the share to two decimals, with halves rounded away from zero. If the table is empty, the share is NULL.

## Output

One row with one column, `next_day_share`.
