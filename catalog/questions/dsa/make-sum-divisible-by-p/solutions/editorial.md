## Try every run

The run to remove can start anywhere and end anywhere after that. Its sum can also be many different numbers, as long as what stays is a multiple of `p`.

The simplest way is to try every run. Fix a start, then take out one more value at a time. After each one, subtract what was taken from the total and check what stays.

The picture below runs this on `nums = [4, 8, 3, 1]` with `p = 5`. The grid has a cell for every run, its row the start and its column the end. Watch the top right cell: it takes out the whole list, so it can't count.

<figure data-figure="every-run"></figure>

It is correct, because no run is skipped. But 100,000 values make about 5 billion runs. That is O(n²) time and O(1) space, which is too slow. We need a way to judge many runs at once.

## Match remainders of the running total

Start with the total. In `[4, 8, 3, 1]` it is 16, which is 1 past a multiple of 5. So the run we take out must also be 1 past a multiple of 5. Then the extra 1 goes with it, and 15, 10 or 5 stays.

The run's sum doesn't have to be 1. Taking out `8, 3` removes 11, which is 1 past 10, and that works too.

Now keep a running total from the front, and only its remainder after dividing by 5. After each value it is 4, 2, 0, 1. A run's sum is the running total at its end minus the one just before it. So the remainder before the run must be 1 less than the remainder at its end.

That tells us exactly what to look for. At each value, work out the wanted remainder: the current one minus the extra. If that is below zero, add `p`. Then ask which starts have that remainder just before them.

Several starts may have it. The end is fixed, so the latest start gives the shortest run. We only need to remember one start for each remainder.

Keep a table from each remainder to the latest start that has it. For each value:

1. Add it to the running remainder, and divide by `p` again.
2. Work out the wanted remainder and look it up.
3. If it is there, measure the run. Keep the shortest that isn't the whole list.
4. Write the current remainder in the table, over any older start. The next run could begin right after this value.

The picture below runs this on the same list. A cell fits when its two labels are equal. Watch remainder 0 in the table: at the third value it moves to a nearer start, and the last value uses it.

<figure data-figure="latest-start"></figure>

A running total like this is called a prefix sum, and the table is a hash map.

### Why nothing is missed

Take the shortest run that works. When we reach its end, its start is already in the table, or a later start with the same remainder is. A later one would make a shorter run, so it must be this one.

That is why the table must move a remainder to its newest start. The picture below keeps the first start instead, on `nums = [1, 3, 2]` with `p = 4`. It finds only the whole list and returns -1, where the answer is 1.

<figure data-figure="first-start"></figure>

### The whole list

The whole list always has the total's own remainder, so the table can offer it at the last value. The length check turns it down. No run is lost, because the table offers position 0 only when no later start fits. On `nums = [1, 2]` with `p = 4`, only the whole list would work, so the answer is -1.

### Cost

Each value costs one lookup and one write, which take constant time on average. So this is O(n) time. The table holds one entry for each different remainder: at most `n + 1`, and never more than `p`. So it is O(min(n, p)) space. In C++ and Java, keep the total in a 64-bit integer, since it can reach 10^14.
