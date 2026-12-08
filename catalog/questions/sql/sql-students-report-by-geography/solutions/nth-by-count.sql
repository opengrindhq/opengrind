WITH RECURSIVE slots(n) AS (
  SELECT 1
  UNION ALL
  SELECT n + 1 FROM slots WHERE n < (SELECT COUNT(*) FROM pupils)
)
SELECT slots.n AS position,
       (SELECT p.pupil_name FROM pupils p
        WHERE p.home_district = 'harbour'
          AND (SELECT COUNT(*) FROM pupils q
               WHERE q.home_district = 'harbour' AND q.pupil_name < p.pupil_name) = slots.n - 1) AS harbour,
       (SELECT p.pupil_name FROM pupils p
        WHERE p.home_district = 'hillside'
          AND (SELECT COUNT(*) FROM pupils q
               WHERE q.home_district = 'hillside' AND q.pupil_name < p.pupil_name) = slots.n - 1) AS hillside,
       (SELECT p.pupil_name FROM pupils p
        WHERE p.home_district = 'riverside'
          AND (SELECT COUNT(*) FROM pupils q
               WHERE q.home_district = 'riverside' AND q.pupil_name < p.pupil_name) = slots.n - 1) AS riverside
FROM slots
WHERE slots.n <= (SELECT MAX(c) FROM (SELECT COUNT(*) AS c FROM pupils GROUP BY home_district))
ORDER BY slots.n;
