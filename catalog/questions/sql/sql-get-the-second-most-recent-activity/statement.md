A gym logs every check-in. Each row of `gym_checkins` is one check-in. `member_id` is the member who came in, `checked_in_at` is the moment they came in, as text in the form 'YYYY-MM-DD HH:MM:SS', and `zone` is the part of the gym they used. No column is ever NULL. A member can have many check-ins, and a member with no check-ins has no rows at all. For any one member, no two check-ins have the same `checked_in_at`.

For each member who has at least one check-in, return the check-in that came second most recently. The most recent one does not count. If the member has only one check-in, return that one instead. A member who has three or more check-ins gets the one just before their latest.

Return the `member_id`, `checked_in_at` and `zone` of that check-in, one row per member. An empty table gives no rows.

## Output

Three columns: `member_id`, `checked_in_at`, `zone`. One row for each member with at least one check-in, in ascending order of `member_id`. Each member appears once.
