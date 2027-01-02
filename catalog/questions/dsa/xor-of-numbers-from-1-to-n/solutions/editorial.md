## Closed form

XOR of two numbers is one operation. But `n` can be a billion, and a billion steps is a lot of work for one small answer. We want it without visiting the numbers.

### The brute force

Do what the question says. Start `result` at 0 and XOR in 1, then 2, and so on up to `n`. The picture below runs this on the first example. Watch what happens to `result` at 3.

<figure data-figure="one-at-a-time"></figure>

This is correct, and it stores one number. But it takes one step for every number, so the time is O(n). At the largest `n` that is a billion steps.

### Why blocks of four cancel

At 3, `result` fell back to 0. That was no accident.

XOR only cares about one thing in each column of digits: whether the count of 1s is odd or even. So take a block: four numbers in a row that start at a multiple of 4. Count the 1s in each column.

<figure data-figure="one-block"></figure>

Every column holds an even number of 1s, so **a full block XORs to 0**. Adding a block to the list changes nothing.

Now lay out the whole list in blocks. We add a 0 in front, which changes no XOR, so that the first block is full too. The picture below does this for the second example.

<figure data-figure="rows-to-ten"></figure>

Only the last row counts, and it holds at most four numbers.

### The four endings

How full is the last row? The remainder `n % 4` says so. It is 0 when `n` is the first number of its block, and 3 when `n` is the fourth. The picture below fills in all four cases.

<figure data-figure="where-it-stops"></figure>

So the code works out `r = n % 4` and returns `n`, `1`, `n + 1` or `0`. An answer like this, worked out from `n` with no loop, is called a closed form.

### Why it is correct

Every number before the last row is in a full block, and full blocks give 0. So the answer is the XOR of the last row alone.

A row starts at a multiple of 4, which ends in `00` in binary. The steps in the picture use only that fact, so they hold for every row. The remainder is always 0, 1, 2 or 3, so no case is missing.

### The trap

It is tempting to return 0 when 4 divides `n`, as if the last block were full. The picture below tries that on `n = 4`.

<figure data-figure="stops-at-four"></figure>

The block was full at 3. A multiple of 4 always starts a new one, so the answer is `n`. The test `multiple-of-four-trap` catches this.

Another slip is to return `n` when the remainder is 2. That forgets the 1 left by the two numbers before it. For `n = 2` the answer is 3, and the test `two` catches it.

### Cost

The code does one remainder, at most three checks and at most one addition, whatever `n` is. That is O(1) time, down from O(n). It stores only `r`, so the space is O(1).
