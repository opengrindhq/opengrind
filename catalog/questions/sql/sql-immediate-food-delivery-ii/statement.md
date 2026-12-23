A laundry keeps its jobs in one table. Each row of `laundry_jobs` is one job: `client_id` booked it on `booked_on` and got it back on `returned_on`. Both dates are text such as '2026-03-07', and neither is ever NULL. A client can have many jobs, and several of them can be booked on the same day.

A client's first jobs are all the jobs booked on that client's earliest `booked_on`. A client is immediate when every one of its first jobs was returned on the day it was booked. Later jobs do not matter.

Find the percentage of clients that are immediate: 100 times the number of immediate clients, divided by the number of clients with at least one job, rounded to two decimals. If the table has no jobs, the percentage is NULL.

## Output

Always one row with one column, `immediate_percent`.
