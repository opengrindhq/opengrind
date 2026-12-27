## Longest chain of compatible columns

A column goes from every row or from none. A deletion that repairs one row may throw away letters another row needed. So we can't sort out the rows one at a time.

The plain way is to try every set of columns to keep, and check that each row stays in order. It is correct, but each column doubles the number of sets. With 100 columns, that is 2^100 sets, far too many.

### Which two columns can both stay?

Start with only two columns. They can both stay when no row falls between them: in each row, the earlier letter is no later in the alphabet than the later one. Equal letters are fine. Say then that the two columns fit.

The picture below tests every pair in the first example. Watch the second pair: the top row is in order, but the bottom row falls. One falling row is enough to separate two columns.

<figure data-figure="fits"></figure>

### Neighbours are enough

Now keep more than two columns. A row is in order when each letter is no later than the next one. So we only need each kept column to fit the kept column just before it.

A list of columns where each fits after the one before is called a chain. The picture below builds one on a longer example, the fourth.

<figure data-figure="chain"></figure>

So keeping the most columns means finding the longest chain, and we delete the rest.

### Find the longest chain

Every chain ends at some column. So for each column `j`, find the longest chain that ends exactly there, and call its size `longest[j]`.

Column `j` alone is a chain of one. In a longer chain, the column just before `j` is an earlier column that fits. Any chain ending at that column can take `j` on. So `longest[j]` is one more than the largest `longest[i]` among the earlier columns `i` that fit, or 1 when none does.

The picture below fills `longest` from left to right. Watch column 4: three earlier columns fit, and it extends the best of them, column 2, not the nearest.

<figure data-figure="longest"></figure>

The largest number is 3, under column 4. It is the chain of columns 1, 2 and 4 from the picture before. The answer is 6 − 3 = 3.

This is the longest increasing subsequence method, with whole columns in place of numbers. Saving each smaller answer to build the next is called dynamic programming.

### Why nothing is missed

Take the best set of columns to keep. It is a chain, and it ends at some column `j`. When we reach `j`, every earlier column already has its number, and we try each one that fits. So `longest[j]` is at least the size of that set. It is never too large, because each number counts a real chain.

### The traps

It is tempting to keep each column that fits after the last one kept. The picture below runs that on `cbb` and `ccc`.

<figure data-figure="greedy"></figure>

The first column fits because nothing is there yet, but then it blocks the two after it. We can't know that when we meet it. `longest` never commits: it keeps an answer for every possible last column.

The longest chain may also end before the last column. In the fourth example the last column's number is 2, so returning 6 − 2 = 4 deletes one column too many. Take the largest number, wherever it is.

### The cost

With `m` columns there are about m²/2 pairs, and testing a pair reads up to `n` rows. So the time is O(m² · n), about 500,000 letter comparisons at the largest size. The space is O(m), for `longest`. The Python code also copies the letters column by column, which takes as much room as the input.
