## Pattern

Sort the items by when they finish, then build the best total one job at a time, looking back for the jobs that fit in front of it.

## Key insight

Jobs that finish by a given start time form the front of the end-sorted list. So the best total that fits before a job is a single lookup into the totals already worked out, and each job costs one search instead of a scan.

## Questions that lead there

1. Take the job that finishes last. Can you tell from the others whether it is worth taking?
2. If you take a job, which other jobs are still allowed beside it?
3. Once the jobs are sorted by end time, which earlier jobs can come before a given one? Do they form a block?
4. For a job, how do you find where that block ends quickly?
5. What do you store for each prefix so that the answer is a lookup, not a recalculation?

## Traps

- **Taking the most profitable job first.** Ask what one big job does to the smaller jobs it overlaps. Let them run `greedy-profit-trap`.
- **Taking the job that finishes first.** Ask whether finishing early means earning well. Let them run `earliest-finish-trap`.
- **Treating a job that ends exactly at a start as a clash.** Ask what the statement says about a job that begins the moment another stops. Let them run `touching-chain`.
- **Forgetting to sort the jobs.** Ask what the search relies on. Let them run `unsorted-jobs`.

## Prerequisites

- Sorting a list of pairs or records by one field.
- Binary search on a sorted list, and which position it returns for a value that is not in the list.
- Writing a table of best totals where each row depends on earlier rows.
