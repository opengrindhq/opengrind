A music app logs plays. Each row of `track_plays` is one play: `member_id` is the member who played `track_id` on the day `played_on`. `played_on` is text such as '2026-02-01'. The same member can play the same track many times, on one day or on several days. Neither column is ever NULL.

`buddy_links` holds the friendships. Each friendship is one row, with the two members in `member_a` and `member_b`. The row can list the two members in either order, and a friendship is never stored twice. Neither column is ever NULL.

Recommend member y to member x when all of these hold:

- x and y are different members.
- x and y are not friends. A friendship counts whichever order its row lists them in.
- At least three different tracks each have a day on which both x and y played that track. A track counts once, however many plays it has and however many days it was played on. The three tracks may come from different days, but on each of them the two members must have played it on the same calendar day.

Return one row for each recommendation. If y is recommended to x, then x is also recommended to y, so both rows appear. A pair that qualifies on several days still appears only once.

## Output

Two columns: `member_id` (the member who receives the recommendation) and `suggested_member_id` (the member recommended to them). One row for each recommendation, in any order.
