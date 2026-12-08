A workshop keeps one row for each yard worker. Each row of `yard_workers` is one worker, with a `weekly_pay` in whole pounds. Neither column is ever NULL. Two workers are in the same band when their `weekly_pay` is equal. Some pays are held by two or more workers, and some pays are held by one worker only.

Return every worker whose pay is shared with at least one other worker. Give each shared pay a `band_no`. Band 1 is the lowest shared pay, band 2 the next lowest shared pay, and so on. Band numbers follow on from each other with no gaps, so a pay held by a single worker takes no number and leaves no gap. A worker paid alone is never in the result.

For each worker in the result, give `worker_no`, `worker_name`, `weekly_pay` and `band_no`. If no pay is shared, or the table is empty, return no rows.

## Output

Four columns: `worker_no`, `worker_name`, `weekly_pay`, `band_no`. One row for each worker in a shared pay. Order the rows by `band_no` ascending, then by `worker_no` ascending. Names play no part in the order.
