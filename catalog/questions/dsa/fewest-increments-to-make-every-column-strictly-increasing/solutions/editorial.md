## Add 1 wherever the rule breaks, and sweep again

Fixing one cell can break the next. Raise a cell, and it may catch up with the cell below it, which was fine a moment ago.

The simplest way is to follow the rule as it is written. Work on a copy of the grid. Sweep it from the top row down, and add 1 to every cell that is not bigger than the cell above it. Keep sweeping until a whole sweep adds nothing.

The picture below runs this on the fourth example. Each step is one sweep. Watch the third sweep: the 4 in column 0 was fine until then, and now it breaks the rule.

<figure data-figure="sweeps"></figure>

This gives the right answer. A cell gets a 1 only when it is not bigger than the cell above, and cells never go down. So every 1 added was needed.

It is slow, though. Each sweep lifts a cell by at most 1, so a cell that must climb by 2,000 needs about 2,000 sweeps. If `k` is the largest climb, that is O(m × n × k) time. The copy takes O(m × n) space.

## Raise each cell only as far as needed

Two facts let us visit each cell just once.

First, columns never affect each other. The rule only compares a cell with the one above it, so we can finish one column before we look at the next.

Second, a cell depends only on what is above it. So go down the column from the top. By the time we reach a cell, the cell above has its final number, and we can jump straight to the answer:

- If the cell is already bigger than where the cell above ended, leave it.
- If not, raise it to one more than that, and add the difference to the total.

The picture below walks the same example. The right grid fills with the number each cell ends at. The arrow shows which number the new cell has to beat.

<figure data-figure="walk"></figure>

Taking the smallest step that works at each cell is called a greedy choice. It needs a reason to be safe.

### Why nothing smaller works

The top cell can stay as it is, and it can't go any lower. The next cell must beat it, and we give it the lowest number that does. The same holds all the way down, so every cell ends at the lowest number it can have in any valid grid.

Could raising a cell further help later? No. It costs more now, and the cell below then has a higher number to beat.

### The near miss

Compare with the number the cell above **ended at**, not the one it was given. On the `stacked-ones` test, a single column of three 1s, comparing with the given numbers returns 2. The middle 1 becomes 2, so the bottom 1 must become 3, and the answer is 3.

The code starts each column with `above = -1`. Cells are never below zero, so the top cell always beats it and stays. Starting at 0 would raise a top cell of 0 for no reason.

### Cost

Each cell is visited once, with constant work, so this is O(m × n) time. We keep only the total and the number the cell above ended at, which is O(1) space. The grid itself is never changed.
