## Try every set of flipped columns

One flip changes a cell in every row. Fixing one row may break another, so we can't choose flips row by row and add up the results.

The simplest way is to try them all. Each column is flipped or left alone. For each set of columns, flip them, then count the rows that hold one repeated value.

The picture below runs this on the first example. Each line of the table is one set of flips. Watch where each row turns green.

<figure data-figure="every-set"></figure>

This is correct, because no set is skipped. But every extra column doubles the number of sets. That is O(2^n · m · n) time, hopeless for 300 columns. The flipped copy of the grid takes O(m · n) space.

## Compare every pair of rows

Look again at the finished table. Each row turned green exactly twice. To make a row all 0s, we must flip exactly the columns where it holds 1. To make it all 1s, we flip exactly the others. No other set works.

Those two sets are opposites, so exactly one of them leaves the first column alone. Call that one the row's flips. It turns every cell into the row's first cell. A column is in it when its cell differs from the first cell, which is `cell ^ row[0]` in code.

So two rows can count together exactly when their flips are the same. The picture below takes each pair of rows and compares their flips.

<figure data-figure="compare"></figure>

Each row of the grid of pairs counts the partners of one row. The fullest one gives the answer, 2.

With `m` rows there are m² comparisons of `n` cells, so this is O(m² · n) time. The two lists of flips take O(n) space. Most of that work is repeated: the same row's flips are written again for every partner.

## Count rows by their label

A row's flips depend on that row alone. So write them once, and use them as the row's label. Rows with the same label form a group that can count together. The answer is the size of the largest group.

No row needs to be compared with another. A hash table keeps the number of rows under each label, and each row adds one to its own.

The picture below runs this on a grid of four rows. Watch the last row: it is the opposite of the row above it, and still lands under the same label.

<figure data-figure="count-labels"></figure>

### Why it's correct

Rows with the same label become constant under the same flips, so a whole group can always count. Rows with different labels never count together, because they share no set of flips. So no choice of flips beats the largest group.

Counting identical rows is the near miss. On `[[1, 0, 0], [0, 1, 1], [0, 0, 1]]` it finds no two equal rows and returns 1. The first two rows are opposites, so one set of flips makes one all 0s and the other all 1s. The answer is 2.

### Cost

Each cell is read once to build its row's label, so this takes O(m · n) time. If every label is different, the table holds all of them, which is O(m · n) space.
