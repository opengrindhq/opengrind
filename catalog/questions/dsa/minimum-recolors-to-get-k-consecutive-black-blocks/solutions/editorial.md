## Count the whites in every window

Any `k` blocks in a row could be the cheapest to paint. We have to compare them all, and we don't want to read the same blocks again and again.

First, what does one choice cost? Call `k` blocks in a row a window. Black blocks need nothing, and each white block needs one move. So a window costs exactly as many moves as it has whites. The answer is the lowest count of whites in any window.

The simplest method takes each starting position and counts the whites in the `k` blocks from there. The picture below does this for the fourth example, with `k = 4`. The grid has one row for each window. Watch how much of it turns orange: those blocks were already read for an earlier window.

<figure data-figure="every-window"></figure>

This is correct, because no window is skipped. There are `n - k + 1` windows, and each one reads `k` blocks. That is O(n × k) time and O(1) space. With at most 100 blocks it is fast enough here, but most of the reading is repeated.

## Slide the window and update the count

Put two neighbouring windows side by side. They share all but two blocks: the first of the old window, and the last of the new one. When the window moves one place, one block enters and one leaves.

So we never need to recount. Keep the count of whites. Add 1 if the block that enters is white, and take off 1 if the block that leaves is white. The shared blocks stay counted.

The picture below uses the same row. Watch the two coloured ends of each move. When both carry the same letter, the count stays as it is.

<figure data-figure="slide"></figure>

The count is right at every step. It starts as the count of the first window, and each move makes the one change that turns that window into the next. The loop runs until the last block has entered, so every window is compared.

This method is called a sliding window, here one of fixed size.

Three mistakes are common:

- **Nothing leaves.** If we only add, the count can never go down. The picture below shows it on the same row. The test `stale-count-trap` catches it too.
- **Stopping one place early.** The last window is never compared. In `window-at-end`, `WWWWWBB` with `k = 2`, the last window is the only one that is all black.
- **Starting the fewest at 0.** No count is below 0, so 0 always wins. In `whole-row` the answer is 3. Start from the first window's count instead.

<figure data-figure="never-leaves"></figure>

The first window reads `k` blocks. Each of the other `n - k` windows looks at two blocks, whatever `k` is. That is O(n) time. We keep only two counts, so the extra space is O(1).
