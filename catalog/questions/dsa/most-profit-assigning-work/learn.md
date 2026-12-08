## Pattern

Match each item with its best partner when the partners form a ladder: a worker can take any job up to their ability. Sort one side and keep a running best.

## Key insight

Once the jobs are sorted by difficulty, a worker's options are always a prefix of the list. The best profit in that prefix is a single number. Keep it as you go, and each worker needs only a search.

## Questions that lead there

1. For one worker, which jobs are open to them?
2. Does the order of workers matter to any one worker's answer?
3. If a job is harder than another, what does that tell you about who can take it?
4. Once the jobs are in order, what do the open jobs for a worker have in common?
5. What single number describes the best a worker can do, and how could you store it for every position?

## Traps

- **Taking the nearest job.** Ask: "Can a harder job ever pay less than an easier one?" Let them run `easier-pays-more-trap`.
- **Leaving out equal difficulty.** Ask: "Can a worker whose ability is exactly the difficulty take the job?" Let them run `equal-difficulty-trap`.
- **Checking one job per worker.** Ask: "Can the same job be done by many workers?" Let them run `job-reused`.

## Prerequisites

- Sorting a list of pairs.
- Binary search for the last position where a condition holds.
