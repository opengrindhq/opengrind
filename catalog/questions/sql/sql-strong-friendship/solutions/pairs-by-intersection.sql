WITH friend AS (
  SELECT pupil_a AS a, pupil_b AS b FROM classmate_ties
  UNION
  SELECT pupil_b, pupil_a FROM classmate_ties
),
pair AS (
  SELECT a AS pupil_low, b AS pupil_high FROM friend WHERE a < b
),
scored AS (
  SELECT p.pupil_low AS pupil_low,
         p.pupil_high AS pupil_high,
         (SELECT COUNT(*) FROM (
            SELECT b FROM friend WHERE a = p.pupil_low
            INTERSECT
            SELECT b FROM friend WHERE a = p.pupil_high
          )) AS shared_friends
  FROM pair p
)
SELECT pupil_low, pupil_high, shared_friends
FROM scored
WHERE shared_friends >= 3
ORDER BY pupil_low, pupil_high;
