A print shop keeps one row in `print_lines` for each line of each print job. `job_id` is the job, `line_no` numbers the lines of that job, and `copies` is how many copies that line asked for. No column is ever NULL, and each pair of `job_id` and `line_no` is unique.

- A job's largest line is the highest `copies` among its lines.
- A job's average is the mean of `copies` over its lines. A job with one line has an average too.
- The best average is the highest of these averages over all jobs. It is one number for the whole table, and it is not rounded.

Return every job whose largest line is strictly greater than the best average. If no job qualifies, return no rows.

## Output

Two columns, in this order: `job_id` and `largest_copies`, the job's largest line. One row for each returned job, ordered by `job_id` ascending.
