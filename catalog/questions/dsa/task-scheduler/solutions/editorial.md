## Run one interval at a time

Walk through the intervals in order. In each one, look at the letters whose wait is over, and run the one with the most jobs left. If no letter is ready, the interval is idle. Stop when every job has run. The count of intervals is the answer.

Running the letter with the most jobs left as soon as it is ready never wastes an interval, so this gives the right answer. But it works one interval at a time and checks up to 26 letters for each one, so the time is O(26 × T), where T is the answer. At these limits T stays near a million, so this walk is still short and passes every test. The space is O(1).

## Count the rows of the most frequent letter

Let the most frequent letter have `most` jobs. Its jobs need `most - 1` full waits, so they split the schedule into `most - 1` rows. Each row is one job followed by `n` waiting intervals, so a row is `n + 1` long. After those rows comes a final partial row: the last job of every letter tied for the most jobs runs there. So the total is `(most - 1) × (n + 1) + tied`.

The other letters fill the gaps in the rows for free. The only time they add length is when there are more jobs than the schedule has slots, so the answer is never less than the number of tasks.

On the second example, `Q, Q, Q, R, S` with `n = 2`: `Q` has `most = 3` jobs and only `Q` ties for that, so `tied = 1`. The formula gives `(3 - 1) × 3 + 1 = 7`. The rows are `Q R S`, `Q _ _`, and then `Q`. There are five jobs, which is less than 7, so the answer is 7.

The count is one pass over the tasks plus a fixed check of 26 letters: O(m) time, where m is the number of tasks, and O(1) space.
