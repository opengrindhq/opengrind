SELECT p.pupil_name AS pupil_name,
       i.instrument_label AS instrument_label,
       (SELECT COUNT(*)
        FROM grade_sittings g
        WHERE g.pupil_id = p.pupil_id
          AND g.instrument_code = i.instrument_code) AS sittings
FROM pupils p
CROSS JOIN instruments i;
