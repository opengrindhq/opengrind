## Check every window

What's hard here: one repeat is fine and two are not, and you don't know where the longest allowed piece begins. The direct answer is to check them all.

Call a piece under test a window. Try every start and every end. For each window, walk through its digits and count the repeats. Keep the longest window with at most one.

The picture below does this on the last example, `8899777`. The grid has a cell for every piece: its row is the start, its column the end. Each step settles one row.

<figure data-figure="every-window"></figure>

No piece is skipped, so the answer is right. With at most 50 digits it is also fast enough: about 21,000 pairs of neighbours are compared. But the work grows with the cube of the length. That is O(n³) time and O(1) space.

The waste is in the overlap. Start 1 counts the same repeats that start 0 has just counted.

## Track the last repeat

The insight: when a window takes in a second repeat, only the older repeat has to go. To break a repeat you don't need to drop both its digits. Dropping the first one is enough.

So keep one window, from `start` to `end`, and remember `last_repeat`, the place of the second digit of the newest repeat. For each new digit:

1. If it equals the digit before it, that is a new repeat. If the window already holds one, move `start` to `last_repeat`, the older repeat's second digit.
2. Record the new repeat in `last_repeat`.
3. Compare the window's length with the best.

In the picture below, a new repeat turns orange, and a brace marks the one the window already held. When there are two, `start` lands on the second digit of the older pair. Each step settles a whole column of the grid: every piece with the same end.

<figure data-figure="last-repeat"></figure>

A window that moves along like this, with both ends only going right, is called a sliding window.

### Why nothing is missed

An earlier start holds both repeats, and taking in more digits never removes one. So those starts are out for good. A later start gives a shorter window. So for each end, this window is the longest allowed piece. The longest of them is the answer.

### The traps

It is tempting to begin again at the new repeat. Here is that code on `11223`.

<figure data-figure="restart"></figure>

It returns 3, but the answer is 4. The second `1` alone is no repeat, and the code threw it away.

Three equal digits are the other trap. They are two repeats that share the middle digit, so `0000` gives 2. Code that counts a run of equal digits as one repeat returns 4.

### Cost

Each digit joins the window once, and `start` jumps straight to its new place. That is constant work per digit, so O(n) time. Only a few numbers are stored, so it is O(1) space.
