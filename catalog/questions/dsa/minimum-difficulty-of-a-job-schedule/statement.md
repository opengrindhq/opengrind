You have a run of jobs that must be done in order, and a number of days `d`. Job `i` has difficulty `job_difficulty[i]`.

Split the jobs into `d` groups of consecutive jobs, one group per day. Every day must get at least one job, and every job is done on exactly one day.

A day's difficulty is the hardest job done that day. The difficulty of a schedule is the sum of its days' difficulties.

Return the lowest difficulty any schedule can reach. If the jobs cannot give every one of the `d` days at least one job, return `-1`.

## Constraints

- `1 <= job_difficulty.length <= 300`
- `0 <= job_difficulty[i] <= 1000`
- `1 <= d <= 10`
