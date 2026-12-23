A studio logs every check-in in the table `studio_checkins`. Each row is one check-in: `member_id` is the member who came, and `checked_in_at` is the date and time, as text such as '2026-05-02 08:30:00'. A member can check in many times on the same day. No column is ever NULL.

Look at the 30 days from 2 May 2026 to 31 May 2026. Both of those days are included, whatever the time of the check-in.

For each day, count the different members who checked in. A member who came several times on one day counts once for that day.

Leave out days with no check-ins.

## Output

Two columns: `checkin_day`, the date as text such as '2026-05-02', and `active_members`, the number of different members that day. One row for each day with a check-in, in ascending order of `checkin_day`.
