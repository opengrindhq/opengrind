## Check every job for every worker

Each worker can do some of the jobs. For each worker, look at every job whose difficulty is at most their ability, keep the best profit, and add that to the total. This is correct, because a worker's choice never depends on another worker.

With ten thousand jobs and ten thousand workers there are a hundred million pairs to check: O(n × m) time, O(1) space. With these limits it still fits, but the work grows with the product of the two sizes, so ten times more of each would be a hundred times more work. The sorted approach below does far less.

## Sort the jobs and keep the best profit so far

Sort the jobs by difficulty. Then walk the sorted list and remember the best profit seen so far at each position. Call that list `best`. Because the list is sorted, every job a worker can do sits in one block from the start, and `best` at the end of that block is the worker's answer.

For each worker, binary search for the first job that is too hard for them. The answer is `best` just before that position, or `0` if there is none. Each worker costs one search.

On the first example, `difficulty = [5, 9, 3]`, `profit = [30, 50, 10]`:

| Job, sorted by difficulty | Difficulty | Profit | Best so far |
|---|---|---|---|
| 0 | 3 | 10 | 10 |
| 1 | 5 | 30 | 30 |
| 2 | 9 | 50 | 50 |

The worker with ability 4 stops before the job at difficulty 5, so they get `best` at position 0: 10. The worker with ability 9 gets the best at the last position: 50. The worker with ability 2 gets nothing. The total is 60.

Sorting costs O(n log n). Each worker costs O(log n) for the search. The total is O((n + m) log n) time and O(n) space.
