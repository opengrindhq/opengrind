WITH numbered AS (
  SELECT worker_no, worker_name, weekly_pay,
         COUNT(*) OVER (PARTITION BY weekly_pay) AS same_pay,
         DENSE_RANK() OVER (ORDER BY weekly_pay) AS band_no
  FROM yard_workers
)
SELECT worker_no, worker_name, weekly_pay, band_no
FROM numbered
WHERE same_pay >= 2
ORDER BY band_no, worker_no;
