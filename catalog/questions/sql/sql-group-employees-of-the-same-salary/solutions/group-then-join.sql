WITH shared AS (
  SELECT weekly_pay
  FROM yard_workers
  GROUP BY weekly_pay
  HAVING COUNT(*) >= 2
),
banded AS (
  SELECT weekly_pay, DENSE_RANK() OVER (ORDER BY weekly_pay) AS band_no
  FROM shared
)
SELECT w.worker_no, w.worker_name, w.weekly_pay, b.band_no
FROM yard_workers w
JOIN banded b ON b.weekly_pay = w.weekly_pay
ORDER BY b.band_no, w.worker_no;
