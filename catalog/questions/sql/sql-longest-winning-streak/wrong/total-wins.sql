SELECT player,
       SUM(CASE WHEN outcome = 'W' THEN 1 ELSE 0 END) AS longest_win_streak
FROM league_matches
GROUP BY player
ORDER BY player;
