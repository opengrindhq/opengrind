A laundry takes bookings for pressing and returns. Each row of `laundry_jobs` is one job. `client_id` is the client who booked it, `booked_on` is the day it was booked, and `returned_on` is the day it was handed back. Both dates are text such as '2026-03-07'. Neither date is ever NULL. A client can book many jobs, and several jobs can share a day.

A client's first booking day is the earliest `booked_on` of that client. The client's first jobs are all the jobs booked on that day. If a client booked two or more jobs on that day, every one of them counts as a first job. A client is immediate when every one of its first jobs was returned on the day it was booked, that is, `returned_on` equals `booked_on`. Later jobs do not matter.

Look at every client who has at least one job. Work out the share of those clients that are immediate: 100 times the number of immediate clients, divided by the number of clients, rounded to two decimals. If there are no jobs at all, return one row with NULL.

## Output

One column, `immediate_percent`, with one row. The row can come in any order.
