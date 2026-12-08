WITH RECURSIVE slots(n) AS (
  SELECT 1
  UNION ALL
  SELECT n + 1 FROM slots WHERE n < (SELECT COUNT(*) FROM pupils)
),
ranked AS (
  SELECT home_district AS district,
         pupil_name AS name,
         ROW_NUMBER() OVER (PARTITION BY home_district ORDER BY pupil_name) AS pos
  FROM pupils
)
SELECT slots.n AS position,
       MAX(CASE WHEN ranked.district = 'harbour' THEN ranked.name END) AS harbour,
       MAX(CASE WHEN ranked.district = 'hillside' THEN ranked.name END) AS hillside,
       MAX(CASE WHEN ranked.district = 'riverside' THEN ranked.name END) AS riverside
FROM slots
LEFT JOIN ranked ON ranked.pos = slots.n
WHERE slots.n <= (SELECT MAX(c) FROM (SELECT COUNT(*) AS c FROM pupils GROUP BY home_district))
GROUP BY slots.n
ORDER BY slots.n;
