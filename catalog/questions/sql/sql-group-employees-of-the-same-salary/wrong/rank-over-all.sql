WITH ranked AS (
  SELECT worker_no, worker_name, weekly_pay,
         RANK() OVER (ORDER BY weekly_pay) AS band_no,
         COUNT(*) OVER (PARTITION BY weekly_pay) AS same_pay
  FROM yard_workers
)
SELECT worker_no, worker_name, weekly_pay, band_no
FROM ranked
WHERE same_pay >= 2
ORDER BY band_no, worker_no;
