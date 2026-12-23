Each row of `yard_workers` is one worker in a workshop, with their `weekly_pay` in whole pounds. No column is ever NULL.

A pay is shared when two or more workers have exactly that `weekly_pay`. Return every worker on a shared pay, and leave out every worker whose pay nobody else has.

Give each shared pay a `band_no`. The lowest shared pay is band 1, the next lowest shared pay is band 2, and so on with no gaps. A pay that only one worker has gets no number and uses none up.

## Output

Four columns: `worker_no`, `worker_name`, `weekly_pay` and `band_no`, with one row for each worker on a shared pay. Order the rows by `band_no`, then by `worker_no`, both ascending. If no pay is shared, or the table is empty, return no rows.
