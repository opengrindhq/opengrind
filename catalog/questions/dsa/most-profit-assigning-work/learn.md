## Pattern

Sort one list, keep a running best along it, then find each query's place with a binary search.

## Key insight

With the jobs in order of difficulty, the jobs a worker can do are always one block at the left. The best pay in that block is one number, and we can write it down before any worker asks.

## Questions that lead there

1. Show `question`. Pick the worker with ability 5. Which jobs can they do, and which one should they take?
2. Does that choice change anything for the next worker? Why not?
3. How would you find the total with no cleverness at all? Show `every-pair`, then step through it.
4. How many checks is that for 10,000 jobs and 10,000 workers? What does each worker do all over again?
5. Suppose the jobs stood from easiest to hardest. If a worker can do one job, what do you know about the jobs before it?
6. A harder job pays less than an easier one. Who would ever take it? Show `running-best`, then step through it.
7. Now a worker arrives. Which one box of `best` holds their answer? Show `open-block`, and stop at the worker with ability 8.
8. What should a worker earn when even the easiest job is too hard?
9. You look at the middle job. What does one answer, can or can't, tell you about the jobs on each side? Show `search`, then step through it.

## Traps

- **Taking the hardest job the worker can do.** Ask: "Can a harder job pay less than an easier one?" Let them run `easier-pays-more-trap`.
- **Leaving out equal difficulty.** Ask: "Can a worker of ability 5 do a job of difficulty 5?" Let them run `equal-difficulty-trap`.
- **Using each job once.** Ask: "Is the job gone after one worker takes it?" Let them run `job-reused`.
- **Sorting the difficulties and leaving the profits where they were.** Ask: "Which pay belongs to this job now?" Let them run `unsorted-input`.
- **Reading the box before the first one.** When no job can be done, Python's position -1 is the last box of best, not 0. Let them run `no-worker-qualifies`.

## Prerequisites

- Sorting a list of pairs by the first value.
- Binary search for the last position where a condition holds.
