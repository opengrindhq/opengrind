A workshop keeps two tables. Each row of `workshop_jobs` is one job. `job_code` is different for every job, and `step_count` says how many steps the job has. The steps are numbered from 1 up to `step_count`. A job with a `step_count` of 0 has no steps.

Each row of `step_entries` records that one step ran. `job_code` says which job the step belongs to, and `step_number` says which step it was. The same step can be recorded more than once, and a job can have no records at all. No column is ever NULL.

Find every step that never ran: a step the job should have, with no record in `step_entries` for that job. List each missing step once.

## Output

Two columns: `job_code`, `step_number`. One row for each missing step, in ascending order of `job_code`, then `step_number`. If no step is missing, return no rows.
