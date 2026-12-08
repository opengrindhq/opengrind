SELECT p.pupil_name, i.instrument_label, COUNT(DISTINCT g.sat_on) AS sittings
FROM pupils p
CROSS JOIN instruments i
LEFT JOIN grade_sittings g
  ON g.pupil_id = p.pupil_id AND g.instrument_code = i.instrument_code
GROUP BY p.pupil_id, i.instrument_code;
