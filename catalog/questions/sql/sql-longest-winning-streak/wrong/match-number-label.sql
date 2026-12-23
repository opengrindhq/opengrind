WITH wins AS (
  SELECT player,
         match_no - ROW_NUMBER() OVER (PARTITION BY player ORDER BY match_no) AS label
  FROM league_matches
  WHERE outcome = 'W'
),
runs AS (
  SELECT player, label, COUNT(*) AS len
  FROM wins
  GROUP BY player, label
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
