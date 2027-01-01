## Grow every arrangement

Place the numbers from left to right, and you must remember which ones are used. With 200 letters, there are far too many sets of used numbers to remember.

So don't fix the numbers yet. Keep only the order of the ones placed so far: with three placed, call them 0, 1 and 2. Each letter adds one number at the end. We pick its rank, meaning how many of the placed numbers are smaller than it. The numbers at that rank or higher move up by one to make room.

The picture below grows arrangements for `s = IDD`. Watch what happens when the new number takes the last number's own rank. The last number moves up, so the step is still a fall.

<figure data-figure="make-room"></figure>

Moving numbers up never changes their order, so the earlier letters still hold. And each permutation is built exactly once: take off its last number, close the gap, and only one smaller arrangement is left.

So try every rank that fits, letter by letter, and count the full arrangements. The next picture shows all of them.

<figure data-figure="every-order"></figure>

This is correct, but it builds every answer separately. An arrangement takes up to `n` steps of O(n) work, so the time is O(n² · answer). The arrangements on the current path take O(n²) space. Fourteen letters that alternate already have more than a billion answers.

## Count by rank, adding up the row each time

What does the next letter need to know about an arrangement? Only the rank of its last number. That alone decides which ranks fit next. Two arrangements with the same last rank can grow in exactly the same ways, so one count can stand for both.

Keep a grid of counts. Box `(i, j)` holds how many arrangements fit the first `i` letters and end in a number of rank `j`. To fill a box in the next row, ask what rank the last number had before the new one came:

- After an `I`, it ranked lower than `j`. Add the boxes at ranks `0` to `j - 1`.
- After a `D`, it ranked `j` or higher. Add the boxes from `j` to the end of the row.

The picture below fills the grid for the same example. Watch the blue boxes: they start at the left for a rise and run to the right end for a fall.

<figure data-figure="by-rank"></figure>

The last row is 2, 1, 0, 0. It matches the tree: two full arrangements end in 0, and one ends in 1. Building answers from smaller ones like this is called dynamic programming.

The equal rank is the trap. If a `D` adds only the ranks above `j`, then `DD` gives 0 instead of 1.

There are about `n²/2` boxes, and each adds up to `n` others. That is O(n³) time and O(n²) space for the grid.

## Count by rank with running totals

Two neighbouring boxes add up almost the same blue boxes. We keep adding those again.

But every sum starts at one end of the row. So make one pass over the old row and keep its running totals, called prefix sums. The total at rank `j` is the sum of the counts below `j`.

- After an `I`, that total is the new count.
- After a `D`, take the whole row less that total. What is left is rank `j` and higher.

The picture below uses the longer string `IIDI`. Watch the purple row: a rise copies the blue one, and a fall subtracts it from the whole.

<figure data-figure="running-totals"></figure>

The sums are the same as before, so the answer is right for the same reason. At the end, the last number may have any rank, so add up the whole row.

The counts grow fast, so keep each one modulo `10^9 + 7`. After that, the running total can be larger than the whole. In C++, Java and JavaScript the difference is then negative, so add the modulus before taking the remainder.

Each letter takes one pass for the totals and one for the new row. That is O(n²) time. Only one row is kept, so it is O(n) space.
