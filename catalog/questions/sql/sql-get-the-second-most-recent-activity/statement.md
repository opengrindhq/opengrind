A gym logs every check-in. Each row of `gym_checkins` is one check-in:

- `checkin_id` identifies the row. Ids need not follow the order of the times.
- `member_id` is the member who came in.
- `checked_in_at` is when they came in, as text in the form 'YYYY-MM-DD HH:MM:SS'. One member never has two check-ins at the same time.
- `zone` is the part of the gym they used.

No column can be NULL.

For each member in the table, return their second most recent check-in: the one just before their latest. If a member has only one check-in, return that one.

## Output

Three columns: `member_id`, `checked_in_at`, `zone`. One row for each member in the table, in ascending order of `member_id`. An empty table gives no rows.
