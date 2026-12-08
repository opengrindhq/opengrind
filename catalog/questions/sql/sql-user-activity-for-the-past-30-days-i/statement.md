A studio logs every check-in in the table `studio_checkins`. Each row is one check-in by one member. `checked_in_at` holds the date and time of the check-in as text, and `member_id` is the member who checked in. Neither column is ever NULL. A member can check in many times on the same day, and a day can have no check-ins at all.

The window is the 30 calendar days from 2 May 2026 to 31 May 2026, and both of those days are in it. A check-in on 1 May 2026 does not count, and neither does one on 1 June 2026. A check-in on 31 May counts whatever its time of day.

For each day in the window that has at least one check-in, count the different members who checked in that day. A member who checked in three times on one day counts once for that day. Days with no check-ins are not returned.

## Output

Two columns, `checkin_day` and `active_members`. `checkin_day` is the date as text in the form 'YYYY-MM-DD'. `active_members` is the number of different members for that day. One row for each day that has a check-in in the window, in ascending order of `checkin_day`. Each day appears once.
