## Build the corner table, then sort

Every cell ends one rectangle, and we need the XOR of each. What's hard is that the rectangles overlap almost completely, so the same cells get read again and again.

The plain way ignores that. For each cell, XOR its whole rectangle from scratch, then sort the results. A 1000 by 1000 grid has a million rectangles, and an average one holds about 250,000 cells. That is about 250 billion reads, far too many.

But by the time we reach a cell, the corner values above it and to its left are already known. Together their rectangles cover everything except the cell itself. Can we just XOR the two?

Not quite, because the two rectangles share a block. A number XORed with itself is 0, so anything counted twice disappears. The picture below counts how often each cell goes in. Watch the two cells that get crossed out.

<figure data-figure="counted"></figure>

The shared block has a corner value of its own, diagonally up and left. XOR it in once more and the lost cells come back. So each corner value is **above ^ left ^ shared ^ cell**: four numbers, however large the rectangle is.

The next picture fills the whole table this way for the first example. Blue is above, orange is left and pink is shared. Before each step, try the XOR yourself.

<figure data-figure="filled"></figure>

This table is called a 2D prefix XOR. Each new row needs only the row before it, so the code keeps two rows, `above` and `here`. Every finished value goes into the list `values`.

### Pick the kth largest

Now sort the list from largest to smallest and read place `k`. The picture below does it for the third example, where two cells have the same corner value.

<figure data-figure="ranked"></figure>

### Why it's correct

Take any cell of the rectangle other than the cell it ends at. It is in the rectangle above, in the one to the left, or in both. If it is in both, it is in the shared block too, so it is counted three times. Otherwise it is counted once. Both counts are odd, so it stays.

On the top row and in the first column, the missing neighbours are zeros from the border. XOR with 0 changes nothing, so the same line of code works there.

### The tempting slip

Leaving out the shared block looks fine at first. On `[[1, 2], [3, 4]]` the first three values come out right, and then the last one is wrong:

<figure data-figure="without-shared"></figure>

With `k = 1` this version returns 5, but the answer is 4.

Two more slips happen at the end. Sorting from smallest to largest and still reading place `k` from the front gives 7 on the first example, not 11. Dropping equal values leaves only five values in the third example, so there is no sixth.

### Cost

The table takes three XORs for each cell. Sorting `m × n` values costs more, so the time is O(m × n × log(m × n)). For a million values that is about 20 million comparisons. The list takes O(m × n) space.
