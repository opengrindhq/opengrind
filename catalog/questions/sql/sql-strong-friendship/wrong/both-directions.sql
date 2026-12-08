WITH friend AS (
  SELECT pupil_a AS a, pupil_b AS b FROM classmate_ties
  UNION
  SELECT pupil_b, pupil_a FROM classmate_ties
)
SELECT t.pupil_a AS pupil_low,
       t.pupil_b AS pupil_high,
       COUNT(DISTINCT f1.b) AS shared_friends
FROM classmate_ties t
JOIN friend f1 ON f1.a = t.pupil_a
JOIN friend f2 ON f2.a = t.pupil_b AND f2.b = f1.b
GROUP BY t.pupil_a, t.pupil_b
HAVING COUNT(DISTINCT f1.b) >= 3
ORDER BY pupil_low, pupil_high;
