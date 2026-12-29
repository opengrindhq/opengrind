## Copy and compare every window

A window is `k` numbers side by side, and the task is to find the biggest one. There can be up to 100,000 windows, and a window can be long.

The simplest way is to look at them all. Copy the window at each start. Compare it with the best so far, spot by spot, and keep the bigger one.

The picture below does this on the fourth example. Each row of the grid is one window. Watch how much of the grid gets copied, and which spot settles each comparison.

<figure data-figure="copy-each"></figure>

This is correct, because no window is skipped. A row of `n` numbers has `n - k + 1` windows, and each copy takes `k` steps. That is O(n · k) time. With 100,000 numbers and `k` at 50,000, it copies about 2.5 billion numbers. The space is O(k), for the copies.

## Scan the valid starts

In that picture, every comparison ended at the first spot. That is no accident. Two different windows start at two different positions, and no value in the row repeats. So their first numbers always differ, and the first spot where they differ is the first spot of all.

One number per window is therefore enough. Look at every start that has room for `k` numbers, and keep the one with the largest number.

The last such start is `n - k`. From any later position, fewer than `k` numbers are left.

The picture below runs this on the same example. Each step reads the first number of one window and crosses out the window that lost. Copying filled all fifteen cells of the grid. Here five cells are read.

<figure data-figure="first-numbers"></figure>

Only the winner is copied, once, at the end. Keeping the largest value seen so far in one pass is often called a running maximum.

### Why it's correct

The scan reads the first number of every window, because it visits every start from 0 to `n - k`. The window with the largest first number beats each of the others at the first spot. No later number can change that.

### The largest number may not fit

The tempting shortcut is to find the largest number in the whole row and start there. If the window runs off the end, step back until it fits. The picture below runs this on the same example.

<figure data-figure="step-back"></figure>

Stepping back lands on the last window, whatever it holds. Here it returns `[5, 9, 3]`, but the answer is `[6, 1, 5]`. So the limit on the start has to be part of the search, not a repair after it.

### Cost

The scan makes `n - k` comparisons, and the final copy takes `k` steps. Together that is O(n) time. It stores only a few positions, so it needs O(1) space besides the O(k) answer.
