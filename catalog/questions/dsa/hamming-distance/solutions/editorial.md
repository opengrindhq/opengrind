## Compare the digits one column at a time

The distance is about binary digits, but we are given two integers. Nothing in `5` or `3` shows where their digits differ. We need a way to look at one digit at a time.

Two small operations do it. `x & 1` gives the last binary digit of `x`. Then `x >>= 1` drops that digit, so the next one becomes the last.

So we read both numbers from the right, one column per pass. If the two digits differ, we add 1 to `distance`. The picture below runs this on the fourth example, `x = 18` and `y = 11`. Watch the bottom row fill up.

<figure data-figure="columns"></figure>

### When to stop

The loop goes on while either number still has a 1. A number that has run out is 0, and its last digit is 0. Those are the zeros we would have added in front.

It is a mistake to stop when the shorter number runs out. On the second example, `x = 0` and `y = 7`, that loop never starts and returns 0. The answer is 3.

A fixed loop needs care too. The limit is `2^31 - 1`, which has 31 binary digits. A loop over 30 columns fails the test `one-bit-high`, where the only difference is in the highest one.

### Cost

There are at most 31 columns, and each takes a few steps. So this is O(1) time and O(1) space. But the loop spends a pass on every column, including those that match.

## XOR, then clear the lowest 1 until none is left

Look again at the bottom row of that picture. It has a 1 where the digits differ and a 0 where they match. That row is itself a number in binary, and one operation gives all of it: `x ^ y`, called exclusive or (XOR).

So the answer is the number of 1s in `diff = x ^ y`. We want to go straight from one 1 to the next, without stopping at the 0s.

Subtracting 1 finds the lowest 1 for us. That 1 becomes 0, and every 0 to its right becomes 1. Nothing to its left changes. For example, 24 is `11000` and 23 is `10111`.

So AND the number with the one below it. AND keeps a 1 only where both have one. Everything to the left stays, and the lowest 1 is gone: `11000 & 10111` is `10000`.

The picture below runs this on the same two numbers. In the top grid, each orange 1 is a column that differs. Each pass crosses one out.

<figure data-figure="clear-ones"></figure>

### Why it is correct

Each 1 in `diff` stands for one column that differs, and no other column has one. Each pass clears one of them and leaves the others alone. The loop ends when none are left, so `count` is the number of columns that differ. If the numbers are equal, `diff` is 0 and the loop never runs.

### The trap

Subtracting `x` and `y` may look like another way to find where they differ. But subtraction borrows, and a borrow changes other columns. On the first example, `5 - 3` is 2, which is `10` and has a single 1. The answer is 2 columns, and `5 ^ 3` is `110`.

### Cost

There is one pass for each column that differs. That is 3 passes in the picture, where comparing columns took 5. At most all 31 columns differ, so this is O(1) time. It keeps a few integers, so it is O(1) space.
