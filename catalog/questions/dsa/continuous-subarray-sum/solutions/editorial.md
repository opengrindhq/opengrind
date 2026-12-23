## Add up every run

A good run can start anywhere and have any length from two up. Its sum can be any multiple of `k`, not only `k` itself.

The simplest way is to try every run. Fix a start, then take in one number at a time. From the second number on, check whether the sum is a multiple of `k`.

The picture below runs this on `nums = [5, 6, 2, 3, 1]` with `k = 6`. The grid beside the list has a cell for every start and end. Watch the 6 on its own: it is a multiple of 6, but one number is too short.

<figure data-figure="every-run"></figure>

It is correct, because no run is skipped. But when no run is good, 100,000 numbers make about 5 billion runs to check. That is O(n²) time and O(1) space, which is too slow. We need a way to judge many runs at once.

## Match running remainders

Keep one running total from the front of the list. In `[5, 6, 2, 3, 1]` it goes 5, 11, 13, 16, 17.

A run's sum is the total at its end minus the total just before it. The run `6, 2, 3, 1` sums to 17 − 5 = 12.

Now divide both totals by 6. The total 17 is two sixes and 5 left over. The total 5 is no sixes and 5 left over. Subtract, and the leftovers cancel, so only whole sixes remain.

So a run sums to a multiple of `k` exactly when the total before it and the total at its end leave the same remainder. We don't need to add up any run. We only ask whether this remainder came up before, and how far back.

Keep a table from each remainder to the first position where it appeared. For each number:

1. Add it to the running total, and take the remainder after dividing by `k`.
2. If the remainder is new, write it down with this position.
3. If it is in the table, count the places back to it. Two or more means a good run, so return `true`.

The picture below runs this on the same list. Each row of the grid is labelled with the remainder before its runs, each column with the remainder at its end. Watch remainder 5: it comes back too soon, then again far enough away.

<figure data-figure="matching-remainders"></figure>

A running total like this is called a prefix sum. The table is a hash map.

### The run that starts at the front

A run can start at the first number, with nothing before it. The total there is 0, and so is its remainder. So the table starts with remainder 0 at position −1. The picture below shows why, on `nums = [1, 2, 3]` with `k = 6`.

<figure data-figure="run-from-front"></figure>

### Why nothing is missed

Take any good run. The total before it and the total at its end leave the same remainder. The table holds the first place that remainder appeared, which is there or even earlier. So when we reach the run's end, the distance is at least two.

That is why the table never moves a remainder to a later position. On `nums = [5, 0, 0, 0]` with `k = 3`, every total leaves remainder 2. If each one replaced the last, the match would always be one place back. The answer would wrongly be `false`.

### Cost

Each number costs one lookup and at most one write, which take constant time on average. So this is O(n) time. The table holds at most one entry per number, plus the first one, and there are only `k` different remainders. So it is O(min(n, k)) space.
