SELECT DISTINCT r.pupil, r.subject
FROM mock_results r
WHERE (SELECT COUNT(*) FROM mock_results c WHERE c.pupil = r.pupil AND c.subject = r.subject) >= 2
  AND (SELECT l.score FROM mock_results l WHERE l.pupil = r.pupil AND l.subject = r.subject ORDER BY l.sat_on DESC LIMIT 1)
      >= (SELECT f.score FROM mock_results f WHERE f.pupil = r.pupil AND f.subject = r.subject ORDER BY f.sat_on ASC LIMIT 1)
ORDER BY r.pupil, r.subject;
