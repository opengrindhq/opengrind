## Try every set of columns

A row is all or nothing. If it has 1s in two columns and you pick only one of them, you get nothing for that row.

That breaks the obvious shortcut: count the 1s in each column and pick the busiest ones. The picture below tries it on a small grid where one column may be picked. Watch what column 0's two 1s are worth.

<figure data-figure="busiest-first"></figure>

Both of those rows also need column 1, so column 0 covers nothing alone. Column 2 has a single 1, yet it covers a row. Counting 1s one column at a time can't see which columns a row needs together.

So judge a whole pick at once. That sounds slow, but there are at most 12 columns, and each is picked or not. That makes at most 2^12 = 4,096 sets of columns, few enough to try them all.

### Turn each row into a number

For each set, we ask the same thing of every row: does it have a 1 outside the picked columns? To make that quick, store the row's 1-columns as one number. Column 0 is worth 1, column 1 is worth 2, column 2 is worth 4, and so on. The picture below does it for the first example.

<figure data-figure="row-numbers"></figure>

A number used this way, with one bit for each column, is called a bitmask. A set of picked columns is a bitmask too. So counting from 0 to `2^n - 1` visits every set once.

Now one operation answers the question. `mask & ~chosen` keeps the row's 1-columns that were not picked. If nothing is left, the row is covered.

Take row 0, whose number is 5, and pick columns 0 and 1, which is set 3. Then `5 & ~3` is 4. That is column 2, the one the row still needs.

### Try them all

The picture below runs the first example, where exactly two columns must be picked. Each step takes the next set. A set of the wrong size is crossed out at once. For the others, look for red 1s outside the blue columns: each one costs its row.

<figure data-figure="try-sets"></figure>

Three sets have two columns. They cover 3, 2 and 2 rows, so the answer is 3. Row 3 has no 1s, so it is covered every time.

### Why it's correct

A row is covered exactly when it has no 1 outside the picked columns, and that is what the check tests. Every allowed pick is one of the sets we count through, so the best one is tried.

The size check matters as much. Without it, the set of all columns would win every time, because it covers every row. On three rows of three 1s with two columns to pick, that mistake returns 3. The answer is 0.

### Cost

There are `2^n` sets. Counting the columns in a set takes up to `n` steps, and checking it takes one step for each of the `m` rows. That is O(2^n · (m + n)) time. For 12 rows and 12 columns it is under 100,000 steps. The row numbers take O(m) space.
