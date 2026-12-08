## Pattern

One letter sets the length of the schedule, and every other letter fills the waits it leaves behind.

## Key insight

Lay the most frequent letter out with its waits. Its jobs take fixed-size rows, and the other letters can only add length when they can't fit in those gaps. So the answer comes from counting, not from running the schedule.

## Questions that lead there

1. Pick a letter with many jobs. How many intervals must it wait for, in total, between its own jobs?
2. Draw its jobs with the full wait after each one. How long is each block, counting the job itself?
3. How many blocks are there, and what is left at the very end?
4. If two letters both have the most jobs, where does the second one's last job go?
5. Do the other letters ever need extra intervals, or do they only fill gaps?
6. Could the answer ever be shorter than the number of jobs?

## Traps

- **Forgetting the tied letters.** Ask: "If two letters both have three jobs, how many slots does the last row need?" Let them run `tie-with-idle`.
- **Using the wait as the row length.** Ask: "A job and its wait, how long is that block?" Let them run `two-as-one-b`.
- **Waiting for a letter with one job.** Ask whether a letter with a single job needs any wait at all. Let them run `spaced-out`.

## Prerequisites

- Counting items with a map or an array of 26 counters.
- Thinking about the schedule as rows of fixed length.
