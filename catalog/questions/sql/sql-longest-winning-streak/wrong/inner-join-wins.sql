WITH ordered AS (
  SELECT player, outcome,
         SUM(CASE WHEN outcome <> 'W' THEN 1 ELSE 0 END) OVER (
           PARTITION BY player ORDER BY match_no) AS breaks
  FROM league_matches
),
runs AS (
  SELECT player, breaks, COUNT(*) AS len
  FROM ordered
  WHERE outcome = 'W'
  GROUP BY player, breaks
)
SELECT player, MAX(len) AS longest_win_streak
FROM runs
GROUP BY player
ORDER BY player;
