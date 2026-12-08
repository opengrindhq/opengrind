A darts league keeps one row for each match a player has played. Each row of `league_matches` is one result for one player. `player` is the player's name, and no two players share a name. `match_no` gives the order of that player's matches, and it is unique for each player. The numbers do not have to run 1, 2, 3 with no gaps: a missing number is a match that is not in the table, and it does not break a run. `outcome` is 'W' for a win, 'D' for a draw and 'L' for a loss. `outcome` is never NULL. The table may be empty.

For each player, find the longest run of consecutive wins, taken in `match_no` order. A run is a block of wins with no draw or loss in between. A draw or a loss ends the run. The length of a run is the number of wins in it. A player with no wins has a longest run of 0.

Return one row for each player who has at least one row in the table, with the player's name and the length of the longest run.

## Output

Two columns: `player` and `longest_win_streak`. One row for each player, in ascending order of `player`. Each player appears once.
