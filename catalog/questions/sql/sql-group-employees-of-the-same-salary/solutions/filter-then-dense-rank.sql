WITH sized AS (
  SELECT worker_no, worker_name, weekly_pay,
         COUNT(*) OVER (PARTITION BY weekly_pay) AS same_pay
  FROM yard_workers
),
shared AS (
  SELECT worker_no, worker_name, weekly_pay
  FROM sized
  WHERE same_pay >= 2
)
SELECT worker_no, worker_name, weekly_pay,
       DENSE_RANK() OVER (ORDER BY weekly_pay) AS band_no
FROM shared
ORDER BY band_no, worker_no;
