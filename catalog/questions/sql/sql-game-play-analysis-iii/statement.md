A board-game cafe keeps a table, `game_nights`, of who played on which evening. Each row is one guest on one evening. `guest_tag` is the guest, `night_day` is the evening as text, such as '2026-02-03', and `games_played` is how many games the guest finished that evening. It can be 0.

A guest has at most one row for a day, but different guests can share a day. The rows can be stored in any order. No column holds NULL.

For each row, find how many games that guest has finished in total, from the guest's first evening up to and including that row's evening. Don't count other guests' games.

## Output

Three columns, in this order: `guest_tag`, `night_day` and `games_to_date` (the total). Return one row for each row of `game_nights`, ordered by `guest_tag` from A to Z, then by `night_day` from earliest to latest. If the table is empty, the result has no rows.
