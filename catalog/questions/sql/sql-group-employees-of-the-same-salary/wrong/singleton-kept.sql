SELECT worker_no, worker_name, weekly_pay,
       DENSE_RANK() OVER (ORDER BY weekly_pay) AS band_no
FROM yard_workers
ORDER BY band_no, worker_no;
