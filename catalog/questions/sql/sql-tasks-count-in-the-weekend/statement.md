A repair shop logs every job a customer sends in. Each row of `repair_jobs` is one job. `submitted_at` holds the date and time the job was sent in, as text in the form 'YYYY-MM-DD HH:MM:SS'. It is never NULL. Several jobs can share the same time, and a day can have no jobs at all. The table can be empty.

A weekend job is one sent in on a Saturday or a Sunday, at any time of that day. Saturday runs from 00:00:00 to the end of the day, and Sunday runs to 23:59:59. A working job is one sent in on a Monday, Tuesday, Wednesday, Thursday or Friday, at any time of that day. A Friday evening job is a working job, not a weekend job.

Return the number of weekend jobs and the number of working jobs. Every job is in exactly one of the two groups. If there are no weekend jobs, the weekend count is 0, not missing. The result has one row even when the table is empty.

## Output

One row with two columns, `weekend_tasks` and `working_tasks`, holding the count of weekend jobs and the count of working jobs. There is only one row, so order does not apply.
