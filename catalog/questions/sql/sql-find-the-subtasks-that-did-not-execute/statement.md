A workshop runs jobs, and each job has a fixed list of steps. Each row of `workshop_jobs` is one job. `job_code` identifies the job and is unique. `label` is a name for the job. `step_count` is how many steps the job has. It is never NULL, and it can be 0, which means the job has no steps.

Each job's steps are numbered 1 up to its `step_count`. Each row of `step_entries` is one record that a step ran. `job_code` says which job the step belongs to, and `step_number` says which step ran. Neither column is ever NULL. A step can have several records, and a record for one job says nothing about another job. A job can have no records at all.

Return one row for every step that should exist but has no record in `step_entries` for the same job. A job whose steps all have records contributes nothing. A job with `step_count` 0 contributes nothing. Each missing step appears exactly once, even when its job has several records for other steps.

## Output

Two columns: `job_code`, `step_number`. One row for each missing step. Rows are in ascending order of `job_code`, and for equal codes in ascending order of `step_number`. Each pair appears once.
