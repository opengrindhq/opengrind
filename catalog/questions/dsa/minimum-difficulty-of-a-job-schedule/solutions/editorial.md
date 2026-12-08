## Try every split

Think of a schedule as a choice of where each day ends. The first day can end after any job, the second day after any later job, and so on. For each choice, the cost is the sum of the days' hardest jobs. Trying every choice gives the right answer, but the number of choices grows very fast. With 300 jobs and 10 days there are far too many to check, so this only works for short lists. Time is exponential in the number of jobs.

## Fill a table one day at a time

Let `best[i]` be the lowest total for the first `i` jobs, counting only the days handled so far. Before any day, `best[0] = 0` and every other entry is unreachable.

For each new day, build a new row. For a job count `i`, the new day covers jobs `j` to `i - 1` for some `j` below `i`. Its cost is the hardest job in that run. Walk `j` back from `i - 1` and keep a running maximum, add it to the old `best[j]`, and keep the smallest total.

After `d` days the answer is `best[n]`. If `n < d`, return -1 first. Time is O(d n²) and space is O(n).

Take `job_difficulty = [4, 1, 8, 2, 2]` with `d = 3`. After day one, `best[i]` for `i = 1` to `5` is 4, 4, 8, 8, 8, since one day covering the first `i` jobs costs their maximum. After day two, the values for `i = 2` to `5` are 5, 12, 10, 10. After day three, `best[5]` is 12: the first day covers jobs 0 to 2 (cost 8), the second covers job 3 (cost 2), and the third covers job 4 (cost 2).
