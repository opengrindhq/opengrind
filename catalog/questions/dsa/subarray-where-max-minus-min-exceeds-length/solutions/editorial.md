## Check every block

A wide gap is not enough here. Every entry between the two extremes raises the bar, so a long block needs a wider gap than a short one.

The simplest way is to check every block. Fix the start `l` and grow the end `r` one entry at a time. Keep the largest and smallest entry so far, and compare their gap with the block's length.

The picture below does this on the first example. The grid has a cell for every block: the row is the first index, the column the last. The code counts indexes from 0, and adds 1 when it returns positions.

<figure data-figure="every-block"></figure>

No block is skipped, so it is correct. But a million entries make about 500 billion blocks. That is O(n²) time and O(1) space, which is too slow.

## Keep one start for climbs and one for drops

First, most blocks don't need a look. Take any block that qualifies, and cut off everything outside its smallest and largest entries. The gap stays the same and the block gets no longer, so it still qualifies.

<figure data-figure="two-ends"></figure>

So look only at pairs of entries, `i` before `j`. Either the values climb from `i` to `j`, or they drop. Take the climb first.

It must be more than the number of entries, `j - i + 1`. In whole numbers, that means at least `(j - i) + 2`. In the picture below, a row of numbers leaves the start and rises by 1 at every step. The climb has to end at least 2 above that row.

<figure data-figure="one-line"></figure>

Every start's row rises equally fast, so their order never changes. The lowest row is the easiest to clear, for every later entry. Its start has the smallest value minus index, and it is the only start a climb needs.

Now the test is one subtraction. Entry `j` ends a climb when `(arr[j] - j) - (arr[i] - i)` is at least 2.

Drops are the mirror image. Their rows fall by 1 at every step, and the highest row wins. That start has the largest value plus index. The test is that `(arr[i] + i) - (arr[j] + j)` is at least 2.

So walk the list once and keep two starts. The picture below runs this on the first example. Each step tries the new entry with both boxes, then moves a box if the new entry is a better start. Every other block is crossed out unchecked.

<figure data-figure="one-walk"></figure>

The first example ends with a climb. The fourth one ends with a drop.

<figure data-figure="a-drop"></figure>

This pattern is called a running minimum and maximum, here on values shifted by their index.

### Why nothing is missed

If any block qualifies, its two extremes form a pair that qualifies. When the walk reaches the later one, the kept start is at least as good as the earlier one. So the test passes there, or it passed sooner.

The index matters. Keeping the largest value alone fails on `[6, 6, 6, 6, 6, 6, 6, 6, 0]`. It holds on to the first 6, and a drop of 6 over 9 entries is not enough. The last 6 is right beside the 0.

"Greater than" matters too. In `[1, 3, 2, 2, 2]`, the first two entries have a gap of 2 and there are 2 of them. That is equal, so the answer is `[-1, -1]`.

### Cost

Each entry takes constant work, so this is O(n) time. Only two starts and their two numbers are kept, so it is O(1) space.
