WITH friend AS (
  SELECT pupil_a AS a, pupil_b AS b FROM classmate_ties
  UNION
  SELECT pupil_b, pupil_a FROM classmate_ties
),
pupil AS (
  SELECT DISTINCT a FROM friend
)
SELECT p.a AS pupil_low,
       q.a AS pupil_high,
       COUNT(DISTINCT f1.b) AS shared_friends
FROM pupil p
JOIN pupil q ON p.a < q.a
JOIN friend f1 ON f1.a = p.a
JOIN friend f2 ON f2.a = q.a AND f2.b = f1.b
GROUP BY p.a, q.a
HAVING COUNT(DISTINCT f1.b) >= 3
ORDER BY p.a, q.a;
