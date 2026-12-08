WITH ferncliff AS (
  SELECT COUNT(DISTINCT student_id) AS n FROM ferncliff_scores WHERE score >= 90
),
marlow AS (
  SELECT COUNT(DISTINCT student_id) AS n FROM marlow_scores WHERE score >= 90
)
SELECT CASE
         WHEN ferncliff.n >= marlow.n THEN 'Ferncliff'
         ELSE 'Marlow'
       END AS winner
FROM ferncliff, marlow;
