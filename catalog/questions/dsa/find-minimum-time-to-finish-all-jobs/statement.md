You are given a list of integers `jobs`, where `jobs[i]` is the time job `i` takes, and an integer `k`, the number of workers.

- Give every job to exactly one worker. A job can't be shared or split.
- A worker's total is the sum of the times of that worker's jobs. A worker may get no jobs.

The workers work at the same time, so everything is finished when the busiest worker is done. Share out the jobs so that the largest total is as small as possible, and return that total.

Job times may repeat, and `jobs` is in no particular order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= k <= jobs.length <= 12`
- `1 <= jobs[i] <= 10^7`
