A darts league keeps one row in `league_matches` for each result of a player. `player` is the player's name, and no two players share a name. `outcome` is 'W' for a win, 'D' for a draw or 'L' for a loss, and is never NULL.

`match_no` gives the order of a player's matches, and no number repeats for the same player. Numbers can be missing. A missing number does not end a run.

A run is a block of wins in `match_no` order with no draw or loss of that player in between. Its length is the number of wins in it. Find the length of each player's longest run. A player with no wins gets 0.

## Output

Two columns: `player` and `longest_win_streak`. One row for each player in the table, in ascending order of `player`. An empty table gives no rows.
