SELECT dialled_by AS person_a, reached AS person_b, COUNT(*) AS call_count, SUM(seconds) AS total_seconds
FROM intercom_calls
GROUP BY dialled_by, reached
ORDER BY person_a, person_b;
