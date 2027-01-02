## Recount every row after each task

One task is easy to draw. The hard part is the size: with 100,000 rows and 100,000 columns, the matrix has 10 billion cells. We can't store it, and we can't go through it after every task.

We don't need the cells themselves. It is enough to remember which rows and which columns a task has touched. An untouched row has one empty cell for each untouched column. A touched row has none.

So after each task, count the untouched columns. Then go through the rows and add up their empty cells. The picture below does this on the first example. Watch the column of counts on the right: every row is visited again for every task.

<figure data-figure="every-row"></figure>

With `K` tasks this takes O(K × n) time and O(n) space. For 100,000 tasks on 100,000 rows, that is 10 billion row visits, which is too slow.

But look at the sums. Every row adds either 0 or the same number. Adding the same number once for each untouched row is a multiplication.

## Count touched rows and columns

A cell is empty only if its row and its column are both untouched. So the number of empty cells is the untouched rows times the untouched columns.

You can see it by closing the gaps. Slide the touched rows to the bottom and the touched columns to the right. The empty cells now form one solid block. Its height is the number of untouched rows, and its width is the number of untouched columns.

Only these two numbers matter, and a task lowers each of them by at most one. To know whether a row is new, keep the touched rows in a hash set, which stores each value once. Do the same for the columns.

The picture below runs this on the first example. The matrix is on the left and the block is on the right. Watch what happens when a task repeats a row or a column: that side of the block stays the same.

<figure data-figure="pushed-together"></figure>

### Why it's correct

The sets hold exactly the touched rows and the touched columns. Each pair of an untouched row and an untouched column names one empty cell, and every empty cell has one such pair. So the product counts each empty cell once.

The crossing cell of a row and a column needs no special care, because we never subtract cells. Subtracting a full row and a full column takes that cell away twice. With `n = 3` and one task, 9 − 3 − 3 gives 3, but 4 cells are empty.

### The trap: a repeated task

It is tempting to skip the sets and use the number of tasks so far. That works until a row or a column comes up again. The picture below gives the same task three times.

<figure data-figure="repeated-task"></figure>

The correct answer stays at 9. The version that counts tasks answers 9, 4 and 1.

### Cost

Each task adds to two sets and multiplies two numbers, which takes constant time on average. So `K` tasks take O(K) time. Each set holds at most one entry per task, so the space is O(K).

The product can pass the limit of a 32-bit integer. For `n = 100000`, one task leaves 99,999 × 99,999 cells, almost 10 billion. In C++ and Java, hold the two counts in 64-bit integers before multiplying.
