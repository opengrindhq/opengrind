A football league records each finished match as one row of `fixtures`. `home_team` and `away_team` hold the two team names, and `home_goals` and `away_goals` hold the goals each side scored. No column is ever NULL, and every row is a match that has been played. A team may play some matches at home and others away, and a team that only ever plays away still counts.

Each match gives points: 3 to a side that won, 1 to each side of a draw, and 0 to a side that lost.

For each team that took part in at least one match, home or away, work out:

- `played`: the number of matches it took part in.
- `points`: its total points.
- `goals_for`: the goals it scored in all its matches.
- `goals_against`: the goals it conceded in all its matches.
- `goal_difference`: `goals_for` minus `goals_against`.

If `fixtures` is empty, nothing is returned.

## Output

Six columns: `team`, `played`, `points`, `goals_for`, `goals_against`, `goal_difference`. One row for each team, best first. Sort by `points` highest first, then by `goal_difference` highest first, then by `goals_for` highest first, then by `team` in alphabetical order. Team names are unique, so this order is the only one possible.
