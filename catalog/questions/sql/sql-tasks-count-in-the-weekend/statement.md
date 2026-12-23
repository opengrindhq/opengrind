A repair shop logs every job a customer sends in. Each row of `repair_jobs` is one job, and `submitted_at` is the date and time it was sent in, as text like '2026-01-03 10:00:00'. It is never NULL. Two jobs can have the same time, and each one counts.

A job is a weekend job if its date is a Saturday or a Sunday, at any time of that day. Every other job is a working job, so a job sent in late on Friday evening is a working job.

Count the weekend jobs and the working jobs. A count with no jobs is 0. The result has one row even when the table is empty.

## Output

One row with two columns: `weekend_tasks`, the number of weekend jobs, and `working_tasks`, the number of working jobs.
