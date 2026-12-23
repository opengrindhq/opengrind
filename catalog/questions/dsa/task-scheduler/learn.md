## Pattern

Count, don't simulate: the most frequent letter forces a length, and the other letters fill the waits it leaves.

## Key insight

Every job of the most frequent letter but its last starts a row of `n + 1` intervals: the job and its wait. The last row holds one job for each letter tied for the most. If the jobs don't all fit in that length, nothing is idle and the answer is the number of jobs.

## Questions that lead there

1. Show `question`. After a Q runs, what may the machine do in the next two intervals?
2. If you ran the machine one interval at a time, which letter would you pick first, and why? Show `one-slot`, then step through it.
3. In `one-slot`, why could nothing run in interval 6?
4. How many steps would that take with 10,000 equal letters and `n = 100`?
5. Which letter decides how long the schedule is? Show `rows` and step to the blue and grey cells.
6. How long is one full row, counting the job itself? How many full rows are there?
7. B has as many jobs as A. Where does its last job go? Step to B.
8. C has one job. Does it make the schedule longer? Step to C, then to the sum.
9. What if there are more jobs than the rows have room for? Show `full`, then step through it.
10. So which two numbers do you compare, and why is the larger one the answer?

## Traps

- **Forgetting the tied letters.** Ask: "If two letters both have three jobs, how many intervals does the last row need?" Let them run `tie-with-idle`.
- **Using the wait as the row length.** Ask: "A job and its wait, how long is that row?" Let them run `two-as-one-b`.
- **Leaving out the number of jobs.** Ask: "Can 8 jobs run in 7 intervals?" Let them run `example-4`.
- **Adding time for letters with few jobs.** Ask whether they need an interval that wasn't passing anyway. Let them run `one-heavy-letter`.

## Prerequisites

- Counting items with a map or an array of 26 counters.
- Reading a schedule cut into rows of equal length.
