## Pattern

Greedy by profit: take the best-paid job first, and give it the latest free slot it can use. Union-find makes that slot quick to find.

## Key insight

A late slot only helps jobs with late deadlines, but an early slot can help every job. So each job takes the latest free slot by its deadline, and the early slots stay open.

## Questions that lead there

1. Show `question`. The table has five jobs. How many of them can run, and why?
2. Which job would you give a slot to first? Why that one?
3. Which slot would you give it? Show `earliest`, then step through it as far as the job that pays 40.
4. Which jobs are in that job's way? Could they have run somewhere else?
5. So which slot should each job take? Show `latest`, then step through it.
6. The job that pays 20 finds no slot. Could we move one of the jobs before it to make room?
7. Suppose a best schedule leaves out the job you just placed. What could you swap, and would you lose anything?
8. How many taken slots might one job count past when there are 10,000 jobs?
9. Can a taken slot become free again? What could it tell the next search? Show `jumps`, then step through it.
10. The job that pays 30 skips slot 3. Why can't slot 3 be free?

## Traps

- **Taking the earliest free slot.** Ask: "The first job takes slot 1. Where does a job due by slot 1 go now?" Let them run `earliest-slot-trap`.
- **Counting jobs against deadlines.** Ask: "One job is taken. Does that tell you slot 1 is full?" Let them run `count-check-trap`.
- **No place to stop.** Ask: "Every slot up to the deadline is taken. Where does the search end?" Let them run `one-slot-three-jobs`.
- **Worrying about equal profits.** Either job may go first. Ask what the total would be each way, then let them run `profit-ties`.

## Prerequisites

- Sorting a list by one of its values.
- Arrays, and following positions stored in an array.
- Union-find helps, but the pointers can be worked out from the scan.
