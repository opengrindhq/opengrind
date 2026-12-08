WITH first_job AS (
  SELECT client_id, MIN(job_id) AS job_id
  FROM laundry_jobs
  GROUP BY client_id
)
SELECT ROUND(100.0 * SUM(CASE WHEN j.returned_on = j.booked_on THEN 1 ELSE 0 END) / COUNT(*), 2) AS immediate_percent
FROM first_job f
JOIN laundry_jobs j ON j.job_id = f.job_id;
