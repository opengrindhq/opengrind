WITH hits AS (
  SELECT 'Ferncliff' AS uni, student_id FROM ferncliff_scores WHERE score >= 90
  UNION ALL
  SELECT 'Marlow', student_id FROM marlow_scores WHERE score >= 90
),
counts AS (
  SELECT uni, COUNT(DISTINCT student_id) AS n FROM hits GROUP BY uni
)
SELECT CASE
         WHEN f.n > m.n THEN 'Ferncliff'
         WHEN m.n > f.n THEN 'Marlow'
         ELSE 'No Winner'
       END AS winner
FROM counts f
JOIN counts m ON f.uni = 'Ferncliff' AND m.uni = 'Marlow';
