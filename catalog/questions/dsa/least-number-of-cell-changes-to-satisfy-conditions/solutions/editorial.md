## Try every digit for every column

Each column on its own is easy. The trouble is that a good digit for one column may clash with the next.

The first rule ties every cell to the cell below it. So each column must end as one value, top to bottom. The second rule then says that neighbouring columns must differ. The whole grid comes down to one choice per column.

What does a choice cost? To make a column all 4s, we change every cell that isn't a 4. So the price is the number of rows, less the 4s already there. One pass over the grid prices every digit for every column.

It is tempting to stop there and give each column its cheapest digit. The picture below tries that on the last example. Watch the first two finished columns.

<figure data-figure="alone"></figure>

Going left to right and skipping the digit just used doesn't help either. On this grid it makes the first column all 1s. The second column is then pushed off its free 1s and pays for every cell. That comes to 5 changes, but 3 are enough.

We can't tell early which choice is best, so the safe way is to try them all. Pick a digit for the first column, a different one for the next, and so on. Keep the smallest total.

Values above 9 never help. A column has at most two neighbours, so some digit from 0 to 9 clashes with neither. It costs no more than a value the grid doesn't hold.

This is correct, but there are 10 choices for the first column and 9 for each one after. Six columns already make 590,490 choices. We need to stop repeating the same work.

## Price each column against the cheapest different value before it

Suppose the columns so far are settled, and the latest one is all 4s. The next column only needs to avoid 4. It doesn't care what the earlier columns hold.

So for each digit the latest column could end as, only the cheapest way there matters. That is ten totals, however many columns came before. This is dynamic programming: keep the best answer for each ending, and build the next ones from them.

To add a column, take each digit in turn. Its new total is its own price plus the cheapest total before it among the other nine digits.

We don't need to search those nine each time. Every digit can use the cheapest total before it, except the digit that owns that total. That one uses the second cheapest.

The picture below fills the totals for the same grid. Blue boxes build on the cheapest total, and the one orange box builds on the next cheapest.

<figure data-figure="totals"></figure>

The first column ends as 2, though 1 was cheaper there. Keeping all ten totals is what left that way open.

### Why nothing is missed

Take any best way to finish the grid, and look at the digit of one column. The columns before it must be done as cheaply as possible for that digit. If not, we could swap in a cheaper way and lower the total. So the best answer is always built from totals we kept.

The trap is letting a digit build on its own total. On `grid = [[3, 3]]` that returns 0, but the two cells must differ, so the answer is 1.

### Cost

Pricing reads each of the `m × n` cells once. Each column then does a fixed amount of work on ten digits. That is O(m × n) time. The prices take ten numbers per column, so the space is O(n).
