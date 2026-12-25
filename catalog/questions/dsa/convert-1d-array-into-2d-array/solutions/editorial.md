## Cut the list into rows

The elements never change order, so placing them is the easy part. The question is whether they fit at all, and where each row begins in the list.

The plainest way is to place one element at a time. Keep a row number and a column number, and move to the next row when the current one is full. That handles each element once, so it is already fast. But you have two numbers to update at every element, and it is easy to start a new row one cell too early or too late.

Look at the finished grid instead. Each row is `n` neighbours from the list, still side by side. So you don't need to track every cell. You only need to know where each row starts.

There are `i` rows above row `i`, and each of them used `n` elements. So row `i` starts at position `i × n`. It stops just before position `i × n + n`, which is where the next row starts.

Before any of that, compare two counts. The grid has `m × n` cells, and the list has `original.length` elements. If they differ, return an empty list.

The picture below runs this on the first example. Watch where each cut stops, and where the next one starts.

<figure data-figure="cut"></figure>

### Why it's correct

The first row starts at position 0, and each later row starts exactly where the one before it stopped. So no element is skipped and none is used twice. The last row stops at position `m × n`. The count check made sure that this is the end of the list, so nothing is left over.

### The traps

The count check must ask for an equal count. Asking only for enough elements lets a longer list through, as the picture below shows on the test `extra-element`.

<figure data-figure="left-out"></figure>

A list that is too short fails as well. In the third example, 5 elements can't fill the 6 cells of a 2 by 3 grid, so the answer is an empty list too.

The other mistake is the direction. The code below fills the grid down the columns, on the test `square-grid`.

<figure data-figure="down-columns"></figure>

A grid with one row or one column hides this mistake, because there both directions give the same grid.

### Cost

Each of the `m × n` elements is copied once, so the time is O(m × n). Cutting whole rows copies as many elements as placing them one by one. What it saves is the bookkeeping, not the work. You can't do better, since every element must be written into the answer.

The grid holds `m × n` elements, so the space is O(m × n). Beyond the answer, the code keeps only a few numbers. When the counts differ, it returns at once and builds no grid, however large `m` and `n` are.
