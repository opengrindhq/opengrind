## Add up the climbs

One operation can help a long range of positions at once. So the answer is not the sum of the values, and it is not always the largest value either. The hard part is knowing how much work can be shared.

### Build it one height at a time

Stand the target up as columns of squares. An operation adds one square to every column in a range of neighbours, so it is a flat strip.

The direct way is to take each height in turn and count its unbroken strips. The picture below does this for the second example, `target = [1, 3, 2, 2, 6]`. Watch height 3: columns 1 and 4 both need a square there, but the gap between them forces two operations.

<figure data-figure="strips"></figure>

That gives 7. But 100,000 columns with values up to 100,000 mean up to 10 billion squares to look at. We need the count without visiting every height.

### Count where strips start

Every strip has exactly one left end. So instead of counting strips, count the operations that start at each column.

An operation that comes in from the left covers the column before as well. The column before is `previous` tall, so at most `previous` operations can carry on into this one. If this column is taller, the extra squares need operations that start right here.

If it is the same height or lower, nothing needs to start. Enough operations are already running, and any we no longer need just stop. Stopping costs nothing.

The picture below walks the same target. Blue squares are starts and grey ones carry on. At column 4, notice that the operation that made height 3 in column 1 is long gone. The climb from 2 to 6 costs 4.

<figure data-figure="climbs"></figure>

The answer is the number of blue squares: the sum of every climb, with the first column climbing from 0. These are the positive steps between neighbours, the positive part of the **difference array**.

### Why it can't be fewer

At each column, a climb of `rise` forces at least `rise` operations to start there. An operation starts at only one column, so it can't be counted for two climbs. No plan can use fewer than the sum.

The walk also gives a plan that uses exactly that many. Start `rise` operations at each climb, and stop some at each drop.

### Where it goes wrong

- **Counting climbs instead of their height.** `[3, 8]` has two climbs, but it needs 3 + 5 = 8 operations.
- **Adding the drops too.** Drops are negative, so they cancel earlier climbs. `[4, 1, 6]` would give 4 − 3 + 5 = 6, but the answer is 9.
- **Skipping the first climb.** `[1]` needs 1 operation, so the walk must start from height 0.

### Cost

Each value is compared once with the value before it, so this is O(n) time. We keep only the total and the previous value, so it is O(1) space.
