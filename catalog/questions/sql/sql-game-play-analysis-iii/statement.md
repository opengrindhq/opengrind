A board-game cafe keeps one row for each evening that a guest played. Each row of `game_nights` is one guest on one evening. `guest_tag` is the name the guest gave at the door. `night_day` is the evening, as text such as '2026-02-03'. `games_played` is how many games that guest finished that evening, and it can be 0. No column is ever NULL. A guest has at most one row for each day. Different guests can share a day, and the rows can be stored in any order.

For each row of the table, find the guest's total number of games from every evening up to and including that row's evening. Only that guest's own evenings count, so games by other guests never enter the total. Evenings missing from the table add nothing.

Return one row for each row of `game_nights`.

## Output

Three columns: `guest_tag`, `night_day`, `games_to_date`. One row for each row of `game_nights`, ordered by `guest_tag` ascending, then `night_day` ascending. Each pair of `guest_tag` and `night_day` appears once.
