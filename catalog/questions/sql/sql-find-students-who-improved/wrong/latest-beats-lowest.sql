SELECT r.pupil, r.subject
FROM mock_results r
JOIN (SELECT pupil, subject, MIN(score) AS low, COUNT(*) AS exams
      FROM mock_results
      GROUP BY pupil, subject) m
  ON m.pupil = r.pupil AND m.subject = r.subject
WHERE r.sat_on = (SELECT MAX(x.sat_on) FROM mock_results x WHERE x.pupil = r.pupil AND x.subject = r.subject)
  AND m.exams >= 2
  AND r.score > m.low
ORDER BY r.pupil, r.subject;
