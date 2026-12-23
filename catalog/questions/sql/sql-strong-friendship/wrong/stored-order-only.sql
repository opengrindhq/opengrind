WITH pair AS (
  SELECT DISTINCT MIN(pupil_a, pupil_b) AS pupil_low, MAX(pupil_a, pupil_b) AS pupil_high
  FROM classmate_ties
)
SELECT p.pupil_low AS pupil_low,
       p.pupil_high AS pupil_high,
       COUNT(DISTINCT f1.pupil_b) AS shared_friends
FROM pair p
JOIN classmate_ties f1 ON f1.pupil_a = p.pupil_low
JOIN classmate_ties f2 ON f2.pupil_a = p.pupil_high AND f2.pupil_b = f1.pupil_b
GROUP BY p.pupil_low, p.pupil_high
HAVING COUNT(DISTINCT f1.pupil_b) >= 3
ORDER BY p.pupil_low, p.pupil_high;
