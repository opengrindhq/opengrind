## Try every cell

The best meeting cell may be nobody's home, so looking at the homes isn't enough. The safe way is to try every cell. For each one, add up the steps every friend walks to it, and keep the smallest total.

A friend's walk has two parts: the steps up or down, and the steps across. The picture below keeps them in separate grids and adds them in the last one. Watch the two middle grids fill.

<figure data-figure="every-cell"></figure>

No cell is skipped, so the answer is right. But a 200 by 200 grid has 40,000 cells, and it can hold 40,000 friends. That is 1.6 billion walks to add up. With `k` friends the time is O(m × n × k), which is too slow. The list of homes takes O(k) space.

The picture also shows a way out. The steps up or down are the same all along a row. The steps across are the same all the way down a column.

## Meet at the median row and column

The meeting row alone decides the steps up or down, and the meeting column alone decides the steps across. So the grid splits into two smaller questions: which row is best, and which column is best? Neither answer changes the other.

Now each question is about friends on a line. Slide the meeting cell one step along it. Every friend ahead gets one step nearer. Every friend you leave, in your cell or behind it, gets one step further. So the total falls while more friends are ahead than left, and rises once more are left.

The picture below slides down the fourth example, where one friend lives far from the other two. Watch when the total stops falling.

<figure data-figure="slide"></figure>

It turns at the middle friend, however far away the last one lives. The middle value of an ordered list is called the median.

To find it, we need the friends' rows in order, and their columns in order. Sorting isn't needed. Read the grid row by row, and the rows come out in order. Read it again column by column, and so do the columns.

<figure data-figure="in-order"></figure>

Then take the middle item of each list, and add up each friend's distance to it. The picture below does the rows first, then the columns.

<figure data-figure="meet"></figure>

### Why it's correct

The two parts of a walk never affect each other, so the smallest of each gives the smallest total. On a line, moving away from the median never helps. At least half the friends get further with each step, and at most half get nearer.

With an even number of friends there are two middle items. Every position from one to the other gives the same total, so either works. The code takes the later one.

Two near-misses fail here:

- **The average position.** One far friend pulls it away from the rest. For friends in columns 0, 1 and 5 (test `skewed-row`), the average is column 2, with a total of 6. Column 1 gives 5.
- **Collecting the columns while reading row by row.** That list is out of order, so its middle item isn't the median. On test `mid-scatter` it returns 8, and the answer is 6.

### Cost

Each scan reads every cell once, and adding up the walks takes at most one step per cell. So the time is O(m × n). The two lists hold one number per friend, so the space is O(k).
