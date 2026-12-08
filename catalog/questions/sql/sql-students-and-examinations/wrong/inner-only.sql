SELECT p.pupil_name, i.instrument_label, COUNT(*) AS sittings
FROM pupils p
JOIN grade_sittings g ON g.pupil_id = p.pupil_id
JOIN instruments i ON i.instrument_code = g.instrument_code
GROUP BY p.pupil_id, i.instrument_code;
