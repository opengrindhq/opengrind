A football league stores each finished match as one row of `fixtures`. `home_team` and `away_team` are the names of the two teams. `home_goals` and `away_goals` are the goals each of them scored. No column is ever NULL.

A win gives a team 3 points, a draw gives each team 1 point, and a loss gives 0.

Build the league table. For every team that played at least one match, home or away, find:

- `played`: how many matches it played.
- `points`: its total points.
- `goals_for`: the goals it scored in all its matches.
- `goals_against`: the goals scored against it in all its matches.
- `goal_difference`: `goals_for` minus `goals_against`.

Two teams may meet more than once, and every match counts. If `fixtures` is empty, return no rows.

## Output

Six columns: `team`, `played`, `points`, `goals_for`, `goals_against`, `goal_difference`. Return one row for each team. Order by `points`, then `goal_difference`, then `goals_for`, all highest first, and then by `team` in alphabetical order.
