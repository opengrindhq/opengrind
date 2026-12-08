## Compare every pair of jobs

Sort the jobs by end time. Let `chain[i]` be the most profit you can earn when job `i` is the last job taken. Job `i` can follow any earlier job `j` whose end is at or before job `i`'s start. So `chain[i]` is the job's profit plus the best `chain[j]` among those jobs, or just its profit if none fits.

Checking every earlier job for every job is correct and simple. It takes O(n²) time and O(n) space, and with 50,000 jobs there are about a billion pairs to look at.

## Sort by end, then search for the last compatible job

Sort the jobs by end time. Keep `best[i]`, the most profit from the first `i` jobs in that order, with `best[0] = 0`.

For job `i`, the jobs that end by its start form a prefix of the sorted order, because the ends are sorted. A binary search finds `k`, how many of those there are. Taking job `i` gives `best[k] + profit`. Skipping it gives `best[i-1]`. Keep the larger.

On the first example, `start_time = [2, 1, 5]`, `end_time = [4, 3, 7]`, `profit = [30, 10, 25]`. In end order, the jobs are (1 to 3, 10), (2 to 4, 30), (5 to 7, 25):

| Job (start to end, profit) | Jobs ending by its start | Best so far |
|---|---|---|
| 1 to 3, 10 | 0 | 10 |
| 2 to 4, 30 | 0 | 30 |
| 5 to 7, 25 | 2 | 55 |

The third job starts at 5, and both earlier jobs end by then, so `best[2] + 25 = 30 + 25 = 55`.

Sorting takes O(n log n), and each job needs one binary search, so the total is O(n log n) time and O(n) space.
