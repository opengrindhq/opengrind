SELECT p.pupil_name, i.instrument_label, COUNT(g.sitting_id) AS sittings
FROM pupils p
CROSS JOIN instruments i
LEFT JOIN grade_sittings g
  ON g.pupil_id = p.pupil_id AND g.instrument_code = i.instrument_code
GROUP BY p.pupil_name, i.instrument_label;
