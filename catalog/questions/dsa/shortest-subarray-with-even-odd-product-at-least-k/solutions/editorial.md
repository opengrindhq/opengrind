## Try every start

A long run of odd numbers scores 0, and one even number can change that at once. So you can't tell how long a run must be until you count it.

The simplest way is to try every start. Walk right from it, counting even and odd numbers, and stop when the score reaches `k`. Going further only makes a longer run. Keep the shortest run found.

The picture below runs this on `nums = [9, 12, 7, 11, 13, 10, 14]` with `k = 6`. The grid has a cell for every run: its row is the start, its column the end. Each step settles one row.

<figure data-figure="every-start"></figure>

It is correct, because every start gets its shortest run. But each walk counts from nothing, and most of those numbers were just counted by the walk before. When no run reaches `k`, 100,000 numbers take about 5 billion steps. That is O(n²) time and O(1) space.

## Grow right, shrink left

The insight: taking in a number never lowers the score. One count goes up by one and the other stays the same, so their product can't fall. Dropping a number, in the same way, never raises it.

So keep one window and its two counts. Take in numbers on the right until the score reaches `k`. Measure the window, then drop its left number and update one count. If the score still reaches `k`, measure again. If not, take in more.

In the picture below, watch what each drop costs. Dropping an odd number takes 8 down to 6, which is still enough. Dropping the even 12 then halves it, to 3.

<figure data-figure="window"></figure>

A window that grows on the right and shrinks on the left like this is called a sliding window. In the code, `right` is the position of the next number to take in, so the window's length is `right - left`.

### Why nothing is missed

- **Dropping the left number.** The window has just reached `k`. The same start with a later end is only longer, so that start is finished.
- **Taking in the next number.** The window is now below `k`. Every shorter run with the same end sits inside it, so it scores no more.

So `left` and `right` only move forward. The grid holds 28 runs. The window measures three and rules out the rest.

### The trap

The first run that reaches `k` need not be the shortest. The picture below never drops anything, on `nums = [1, 1, 1, 1, 2, 4]` with `k = 2`. It returns 5, but the answer is 3.

<figure data-figure="first-fit"></figure>

Dropping only one number for each one taken in fails on the same list. Four odd numbers are in the window when the 2 arrives, and two of them can go.

### Cost

There is a loop inside a loop, but `right` never moves back. Each number comes in once and leaves at most once. That is at most `2n` moves, so the time is O(n). Only the two ends, the two counts, the score and the best length are kept, so the space is O(1).
