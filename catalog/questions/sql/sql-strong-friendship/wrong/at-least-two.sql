WITH friend AS (
  SELECT pupil_a AS a, pupil_b AS b FROM classmate_ties
  UNION
  SELECT pupil_b, pupil_a FROM classmate_ties
),
pair AS (
  SELECT a AS pupil_low, b AS pupil_high FROM friend WHERE a < b
)
SELECT p.pupil_low AS pupil_low,
       p.pupil_high AS pupil_high,
       COUNT(DISTINCT f1.b) AS shared_friends
FROM pair p
JOIN friend f1 ON f1.a = p.pupil_low
JOIN friend f2 ON f2.a = p.pupil_high AND f2.b = f1.b
GROUP BY p.pupil_low, p.pupil_high
HAVING COUNT(DISTINCT f1.b) >= 2
ORDER BY p.pupil_low, p.pupil_high;
