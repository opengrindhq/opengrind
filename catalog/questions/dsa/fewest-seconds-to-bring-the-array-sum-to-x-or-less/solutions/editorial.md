## Try every plan

Every second we can push one value down to zero, while all the others keep growing. The hard part is choosing which value to reset, and when.

So try every choice. Keep the list of values each plan leaves. Each second, grow every list, then make one new list for each value we could reset. Skipping a reset is allowed, but it never helps, since a reset can only lower the total.

The picture below runs the first example. Watch the list: the first second gives two plans, and each can go two ways in the next.

<figure data-figure="plans"></figure>

With `n` values, no plan needs more than `n` seconds. Once every value can have its own reset, extra seconds can't lower the total further.

Nothing is missed, but the plans multiply by `n` every second. That is O(n · nⁿ) time and space. Ten values already make ten billion plans.

## One table of savings, smallest step first

Look at one value that starts at `start` and grows by `step`. By second `s` it has reached `start + step × s`. Reset it there, and the final total is lower by exactly that amount. The growth after the reset happens either way.

So the saving doesn't depend on how long the plan runs. The total with no resets is easy to work out. We only need the most that resets can remove from it.

### Which value goes last

Resetting the biggest value each second sounds right. The picture below shows it going wrong.

<figure data-figure="biggest"></figure>

Take two values that will both be reset. Their starts are saved in either order. Only `step × s` changes, so the bigger step should take the later second. Swapping any pair that breaks this rule never saves less.

### Build the table

Sort the values by step, smallest first. Each new value then has the biggest step so far. There are two choices for it:

- **Leave it alone.** The saving is what the earlier values gave for the same number of seconds.
- **Reset it last, at second `t`.** It saves `start + step × t`, plus the best the earlier values gave in `t - 1` seconds.

Keep the larger. The picture below fills the table for the third example. At each step, compare the blue box with the orange box plus the new value. The larger one is written.

<figure data-figure="savings"></figure>

Building answers from smaller ones like this is called dynamic programming. Each row only reads the row above, so one row is enough in code.

Fill that row from the last second down to the first. Going up would reset the same value twice: `nums1 = [4, 4, 4, 4]`, `nums2 = [1, 2, 3, 4]`, `x = 10` would return 3 instead of 4.

### Find the earliest second

The last row holds the best saving for every number of seconds. Subtract each from the total with no resets, starting at second 0. The first result within `x` is the answer.

<figure data-figure="check"></figure>

If second `n` fails too, the answer is -1.

### Why we check every second

It is tempting to halve the range of seconds, a binary search. That needs every later second to work once one does, and here it isn't true.

<figure data-figure="halving"></figure>

The lowest totals in this example are 11, 8, 10 and 9. They go down, up, then down again. Checking every second costs almost nothing anyway, because the table is already filled.

### Why it's correct

Some best plan resets each value at most once, because only a value's last reset counts. It fills every second, since each reset saves something. It also puts bigger steps later. The table compares all plans of that shape, so no better one is missed.

### Cost

Sorting takes O(n log n). The table handles `n` values and up to `n` seconds for each, so the time is O(n²). With 1,000 values that is about 500,000 boxes. One row of savings and the sorted list take O(n) space.
