A music app wants to suggest new friends to its members.

Each row of `track_plays` is one play: member `member_id` played track `track_id` on the day `played_on`, a text date such as '2026-02-01'. A member can play the same track many times, on one day or on several.

Each row of `buddy_links` is one friendship, between `member_a` and `member_b`. It is stored once, and either member can come first. No column in either table is ever NULL.

Two members share a track when both played it on the same day. A shared track counts once, however many times or on however many days they both played it. Different shared tracks can come from different days.

Recommend two different members to each other when they share at least three tracks and are not friends.

## Output

Two columns: `member_id`, the member who gets the recommendation, and `suggested_member_id`, the member recommended to them. Each pair gives two rows, one for each member, and no row appears twice. The rows can be in any order.
