WITH first_day AS (
  SELECT client_id, MIN(booked_on) AS first_booked
  FROM laundry_jobs
  GROUP BY client_id
),
first_jobs AS (
  SELECT j.client_id, j.booked_on, j.returned_on
  FROM laundry_jobs j
  JOIN first_day f ON f.client_id = j.client_id AND j.booked_on = f.first_booked
),
per_client AS (
  SELECT client_id,
         MIN(CASE WHEN returned_on = booked_on THEN 1 ELSE 0 END) AS all_same_day
  FROM first_jobs
  GROUP BY client_id
)
SELECT ROUND(100.0 * SUM(all_same_day) / COUNT(*), 2) AS immediate_percent
FROM per_client;
