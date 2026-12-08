WITH bands(band) AS (VALUES ('low'), ('average'), ('high'))
SELECT b.band AS band,
       COUNT(m.member_id) AS member_count
FROM bands b
LEFT JOIN members m
  ON CASE
       WHEN m.household_income < 30000 THEN 'low'
       WHEN m.household_income <= 60000 THEN 'average'
       WHEN m.household_income > 60000 THEN 'high'
     END = b.band
GROUP BY b.band;
