WITH first_day AS (
  SELECT client_id, MIN(booked_on) AS first_booked
  FROM laundry_jobs
  GROUP BY client_id
),
picked AS (
  SELECT f.client_id, MAX(j.job_id) AS job_id
  FROM first_day f
  JOIN laundry_jobs j ON j.client_id = f.client_id AND j.booked_on = f.first_booked
  GROUP BY f.client_id
)
SELECT ROUND(100.0 * SUM(CASE WHEN j.returned_on = j.booked_on THEN 1 ELSE 0 END) / COUNT(*), 2) AS immediate_percent
FROM picked p
JOIN laundry_jobs j ON j.job_id = p.job_id;
