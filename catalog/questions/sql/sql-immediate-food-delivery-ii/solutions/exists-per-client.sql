SELECT ROUND(100.0 * SUM(CASE WHEN NOT EXISTS (
         SELECT 1
         FROM laundry_jobs j
         WHERE j.client_id = c.client_id
           AND j.booked_on = (SELECT MIN(k.booked_on) FROM laundry_jobs k WHERE k.client_id = c.client_id)
           AND j.returned_on <> j.booked_on
       ) THEN 1 ELSE 0 END) / COUNT(*), 2) AS immediate_percent
FROM (SELECT DISTINCT client_id FROM laundry_jobs) c;
