## Table of reachable amounts per position

A query covers a range, but you choose which positions in it go down. A range of 10 positions gives 2¹⁰ choices, for one query alone.

The first temptation is to have no choice at all, and lower the whole range every time. The picture below does that on the first example.

<figure data-figure="forced"></figure>

Position 1 only needs 1, and the first query takes 2 off it. It should have been left out.

Now look at what a choice affects. A query can lower position 0 and skip position 1, or the other way round, or both, or neither. So the choice at one position never limits the choice at another. We can solve each position alone.

For one position, each query that covers it is either used or skipped. The amounts used must add up to exactly its number. So keep the amounts, not the choices: one row of marks, where a mark at `s` means the queries so far can take off exactly `s`.

A new query changes that row in two ways. Skip it, and every mark stays. Use it, and every mark also appears `val` further right.

The picture below does this for the second example. Watch each position's own number: column 4 on the left, column 2 on the right.

<figure data-figure="sums"></figure>

After query 3, the only amounts up to 2 that position 1 can lose are 0 and 1. It was covered by a 3 and a 1, which is 4 in all, yet no choice makes 2. Having enough in total is not the test.

### One row is enough

Each new row only reads the row above. So keep one row for each position and update it in place. The order then matters. The picture below visits the amounts from large to small.

<figure data-figure="down"></figure>

Every box reads a smaller amount that this query has not touched yet. Going from small to large breaks that:

<figure data-figure="up"></figure>

One query was used twice, so the code returns 1 when the answer is -1.

### Why it's correct

After each query, a mark at `s` means some choice of the queries so far takes off exactly `s`. Such a choice either skips the newest query, and its mark was already there, or uses it, and `s - val` was marked before.

We check after every query and stop at the first count where all positions are ready together. Before any query we check too, because an array of zeros needs none.

This is the subset sum problem, solved once for each position.

### Cost

Let `q` be the number of queries, `n` the number of positions and `V` the largest number. Each query visits up to `n` rows of `V` boxes, so the time is O(q · n · V). That is about 10 million steps at the limits. The rows take O(n · V) space.

## Bit pattern of reachable amounts per position

The table is right, but it visits the boxes one at a time, and every box does the same thing: copy a mark `val` places over.

A computer can move 64 marks in one instruction. Write the row as a binary number, where bit `s` is 1 when amount `s` can be taken off. Shifting that number left by `val` adds `val` to every amount at once. An OR joins the two rows.

The picture below runs the same example. Binary puts the smallest amount on the right, so adding moves the marks left.

<figure data-figure="bits"></figure>

The marks match the table's, row for row. There is also no order to get wrong. The shift reads the old row whole before anything is written, so a query can't be used twice.

A set kept in the bits of a number like this is called a bitset. In Python and JavaScript we also cut the bits past the position's number, so the numbers stay small. The Java code keeps them, which changes no answer.

### Cost

A row of `V` bits fits in about `V / 64` machine words. So the time is O(q · n · V / 64), which is 16 words for a number of 1,000. In Java the kept bits can grow a row to 10,000, about 160 words. The space is still O(n · V), counted in bits.
