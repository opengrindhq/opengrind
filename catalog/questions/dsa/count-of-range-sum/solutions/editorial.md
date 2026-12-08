## Check every pair of running totals

Build the running totals, starting from 0: the total of the first `k` numbers, for each `k`. A stretch from one position to a later one has a total equal to the running total at its end minus the running total just before it. So every stretch is a pair of running totals, and counting the stretches means checking every pair.

That is correct and simple. With 100,000 numbers there are about five billion pairs, so the time is O(n²). The running totals take O(n) space.

## Split the running totals and count across the middle

Split the running totals into a left half and a right half. Pairs that sit inside one half are counted by the same method on that half. Pairs that cross the middle are counted with this rule: an earlier total `p` in the left half makes a stretch in range with a later total `r` in the right half when `r - upper <= p <= r - lower`. For each `r`, that is a window of the left totals, and once the left half is sorted, binary searches count the window.

Sorting each half also prepares the level above, so the work at each level is a sort and a search per total. There are about log n levels, so the time is O(n log n), and the space is O(n).

Walkthrough on `nums = [1, -1, 4]`, `lower = 0`, `upper = 3`. The running totals are 0, 1, 0, 4. Split them into [0, 1] and [0, 4]. Inside [0, 1], the later total minus the earlier one is 1, which is in range. Inside [0, 4], it is 4, which is not. Across the middle, for the right total 0 the window is [-3, 0], which holds the left 0, so one stretch counts. For the right total 4 the window is [1, 4], which holds the left 1, so one more counts. The total is 3.
