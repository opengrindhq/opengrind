WITH sides AS (
  SELECT home_team AS team, home_goals AS scored, away_goals AS conceded,
         CASE WHEN home_goals > away_goals THEN 3 WHEN home_goals = away_goals THEN 1 ELSE 0 END AS pts
  FROM fixtures
  UNION ALL
  SELECT away_team, away_goals, home_goals,
         CASE WHEN away_goals > home_goals THEN 3 WHEN away_goals = home_goals THEN 1 ELSE 0 END
  FROM fixtures
)
SELECT team,
       COUNT(*) AS played,
       SUM(pts) AS points,
       SUM(scored) AS goals_for,
       SUM(conceded) AS goals_against,
       SUM(scored) - SUM(conceded) AS goal_difference
FROM sides
GROUP BY team
ORDER BY points DESC, goal_difference DESC, goals_for DESC, team ASC;
