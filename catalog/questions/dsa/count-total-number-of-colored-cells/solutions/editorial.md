## Simulate every minute

The rule is easy to follow for a few minutes. The hard part is that the blue area keeps growing, and `n` can be 100,000.

The direct way is to do what the question says. Keep a set of blue cells, starting with one. Each minute, check the four sides of every blue cell and collect the empty cells found there. Then add them all to the set together. If you added them one by one, blue could spread twice in the same minute.

<figure data-figure="every-minute"></figure>

Watch the crosses. Those cells are checked again every minute and find nothing.

After `n` minutes there are about 2n² blue cells, and every minute checks all of them. That is O(n³) time and O(n²) space. For `n` = 100,000 the set alone would need 20 billion cells.

## Add each minute's new cells

We only need the count, so we don't need the cells. We need the number of new cells in each minute.

Blue moves one step a minute, through sides. So the new cells of minute `t` are exactly those `t - 1` steps from the first cell. The picture below splits them into four lines.

<figure data-figure="four-lines"></figure>

Each line holds `t - 1` cells, so minute `t` adds 4 × (t − 1). Why is a line that long? The green line has one cell in each row it crosses, and it crosses `t - 1` rows. The other lines are the same line, turned.

No cell is missed or counted twice, because every cell has one distance from the first cell. So it is new in exactly one minute.

A common slip is adding 4 × t. On the first example, `n` = 3, that gives 1 + 8 + 12 = 21, and the correct answer is 13.

This is one addition a minute: O(n) time and O(1) space. It is already fast enough for the largest `n`.

## Count the whole area in one step

The loop adds 4 × 1, then 4 × 2, up to 4 × (n − 1). We can add all of that at once. In the picture, the lines of one colour stack into a staircase. A short line of one staircase fits beside a long line of another, and together they always hold `n` cells.

<figure data-figure="two-squares"></figure>

Two staircases fill a square of n × n, except for one row of `n`. There are four staircases, so there are two such squares. With the first cell added, the count is 2n² − 2n + 1.

It also holds for `n` = 1. The staircases are empty then, and 2 − 2 + 1 = 1.

This formula is O(1) time and O(1) space. You save the loop, and the code is a single line.

The trap left is the size of the answer. At `n` = 100,000 it is 19,999,800,001, and a signed 32-bit integer stops at 2,147,483,647. The test `overflow-past-32-bits` has `n` = 40,000, which is already too big.

<figure data-figure="too-big"></figure>

In C++ and Java, copy `n` into a 64-bit integer before you multiply. A 64-bit result doesn't help if the multiplication was done in 32 bits.
