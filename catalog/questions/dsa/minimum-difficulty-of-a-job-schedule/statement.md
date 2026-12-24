You have some jobs that must be done in the given order, and `d` days to do them in. Job `i` has difficulty `job_difficulty[i]`.

Split the jobs into `d` groups of neighbouring jobs, one group for each day. Every day must do at least one job, and every job is done once.

<figure data-figure="question"></figure>

A day costs as much as its hardest job. A schedule costs the sum of its days.

Return the lowest cost any schedule can have. If there are fewer jobs than days, return `-1`.

## Constraints

- `1 <= job_difficulty.length <= 300`
- `0 <= job_difficulty[i] <= 1000`
- `1 <= d <= 10`
