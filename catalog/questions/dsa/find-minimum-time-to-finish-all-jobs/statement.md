The list `jobs` holds how long each job takes. You have `k` workers. Every job must go to exactly one worker, and a worker's total time is the sum of the jobs given to that worker. Some workers may get no jobs at all.

Split the jobs among the workers so that the largest total time of any worker is as small as possible. Return that smallest possible largest total.

## Constraints

- `1 <= k <= jobs.length <= 12`
- `1 <= jobs[i] <= 10^7`
