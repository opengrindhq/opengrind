## Count up each row, then fix its direction

The numbers are only 1 to n². The hard part is that they change direction on every row, and code that follows them has to change with them.

**The direct way first.** Walk the snake. Stand on the top left cell, write 1, step right, write 2, and so on. At the edge, drop one row and turn round. This writes each number once, so it takes n² steps, and no answer can take fewer. But you have to keep a row, a column and a direction, and test for the edge at every cell. That is where the mistakes come from.

**The insight.** Forget the path and look at one row at a time. Each row holds n numbers that follow each other, so its start number and its direction settle all of it. This saves no time. It saves the bookkeeping.

Count the rows from 0, as the code does. Before row `r` come `r` full rows of n numbers, so it starts at `r * n + 1`. Even rows run left to right. Odd rows run right to left, so count them up in the same way and reverse the list.

The picture below builds the first example, n = 4. Watch the `start` pointer: it jumps to the right end when a row is reversed.

<figure data-figure="row-by-row"></figure>

**Why it is correct.** The rows cut 1 to n² into blocks of n with no gap and no overlap, so every number is used once. Reversing changes the order inside a row, never its numbers. Row 0 is even and runs left to right. From there, even and odd take turns, and so do the directions.

The Python code counts up and then reverses. The other three languages write an odd row directly, from `start + n - 1` down to `start`, which gives the same row.

**The trap: counting from the bottom.** The rule depends on which end row 0 is at. The picture below counts from the bottom instead, on the same example.

<figure data-figure="count-from-bottom"></figure>

The two counts of a row always add up to n - 1. When n is odd that sum is even, so both counts are even or both are odd. The mistake then stays hidden: `example-2`, with n = 7, passes. Try an even n such as `two-rows`.

**The other trap: sorting to reverse.** Sorting a row from largest to smallest also reverses it, but only if numbers are compared. The rows are returned as strings, so it is easy to sort strings by accident. The picture below does that for n = 5.

<figure data-figure="sort-as-text"></figure>

The first example passes with this mistake, because none of its odd rows mixes one-digit and two-digit numbers. The test `five-rows` catches it.

**The smallest grid.** For n = 1 there is only row 0, which is even, so the answer is the single string `1`.

**Cost.** The code writes n numbers in each of n rows, so the time is O(n²). The strings we return take O(n²) space. Beside them, the code keeps only the row it is building, which is n numbers.
