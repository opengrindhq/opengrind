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
),
players AS (
  SELECT DISTINCT player FROM league_matches
)
SELECT p.player AS player,
       COALESCE(MAX(r.len), 0) AS longest_win_streak
FROM players p
LEFT JOIN runs r ON r.player = p.player
GROUP BY p.player
ORDER BY p.player;
