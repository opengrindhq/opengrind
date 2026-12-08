WITH sides AS (
  SELECT home_team AS team, home_goals AS scored, away_goals AS conceded,
         CASE WHEN home_goals > away_goals THEN 3 WHEN home_goals = away_goals THEN 1 ELSE 0 END AS pts
  FROM fixtures
  UNION ALL
  SELECT away_team, away_goals, home_goals,
         CASE WHEN away_goals > home_goals THEN 3 WHEN away_goals = home_goals THEN 1 ELSE 0 END
  FROM fixtures
)
SELECT t.team AS team,
       COUNT(s.team) AS played,
       SUM(s.pts) AS points,
       SUM(s.scored) AS goals_for,
       SUM(s.conceded) AS goals_against,
       SUM(s.scored) - SUM(s.conceded) AS goal_difference
FROM (SELECT DISTINCT home_team AS team FROM fixtures) t
JOIN sides s ON s.team = t.team
GROUP BY t.team
ORDER BY points DESC, goal_difference DESC, goals_for DESC, team ASC;
