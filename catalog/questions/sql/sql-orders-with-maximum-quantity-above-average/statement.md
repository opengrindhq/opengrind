A print shop keeps one row for each line of each print job in `print_lines`. `job_id` names the job, `line_no` numbers the lines of that job, and `copies` is how many copies that line asked for. None of the three columns is ever NULL, and the pair (`job_id`, `line_no`) is unique. A job with one line counts like any other job. A job with no lines has no rows, so it is not considered.

For each job, its largest line is the highest `copies` among its lines. Its average is the mean of `copies` over its lines. The best average is the highest of these averages over all jobs in the table. It is one number for the whole table.

Return every job whose largest line is strictly greater than the best average. A job whose largest line equals the best average is not returned. If no job qualifies, or the table is empty, nothing is returned.

For each returned job, give its `job_id` and its largest `copies`. Averages are compared as they are, with no rounding.

## Output

Two columns, `job_id` and `largest_copies`, with one row for each returned job, in ascending order of `job_id`. Each job appears once.
