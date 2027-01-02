## Grow a gap from every line

The board can be a billion cells wide, so we can't walk over it. Two short lists of lines are all we have. What square do they allow?

Start with the two directions. Horizontal lines only set how tall a hole is. Vertical lines only set how wide it is. So each list can be measured on its own, and the results put together at the end.

The picture below does this on the fourth example. Watch the last step: the widest space is 3 tall and 4 wide, which is not a square.

<figure data-figure="two-directions"></figure>

A square is capped by the smaller of the two gaps. The larger gap can always shrink to match, because we may leave a line in. So the answer is the smaller gap, squared. It is never the two gaps multiplied.

Now we need the widest gap in one list. The simplest way is to try every line as the first one taken out. While the next line on the board is also in the list, take it out too. The first line missing from the list stays, and the gap ends there.

Count the cells, not the lines. Taking out 2 and 3 leaves lines 1 and 4, with three cells between them.

<figure data-figure="grow"></figure>

This is correct, because the widest gap has a first line, and we try every line as the first. But it repeats itself. Line 6 is taken out from starts 4, 5 and 6. And each look for the next line reads the whole list.

With `k` lines in a list, that is up to `k` starts, `k` lines each, and `k` reads for each line: O(k³) time and O(1) space. Lists of 100 lines still finish in time. Much longer ones would not.

## Sort each list and find the longest stretch

The slow part is finding the next line on the board. The list may hold it anywhere.

Sort the list, and there is nothing to find. If line 5 can go, it now sits right after line 4. So one pass is enough, comparing each line with the one before it:

- One more than the line before: they are neighbours on the board, so the same gap grows by a cell.
- Anything else: a line between them stays, so a new gap starts.

The picture below runs this on the same board. Watch the list: the tinted lines are the ones taken out for the gap so far.

<figure data-figure="scan"></figure>

### Why nothing is missed

Every gap we can open comes from lines that follow each other on the board. In the sorted list those lines stand together, so the pass meets each whole stretch. It counts `run` lines gone, which is `run + 1` cells.

Skipping the sort breaks this. On the test `in-order-trap`, the horizontal lines come as 4, 2, 3. Read in that order, they seem to open a gap of 3, and the code returns 9. All three lines can go, so the gap is 4 and the answer is 16.

### Cost

Sorting a list of `k` lines takes O(k log k) time, and the pass after it takes O(k). The sorted copy takes O(k) space. The size of the board, `n` by `m`, never matters.
