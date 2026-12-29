## Count every division

An operation picks any two numbers, so there are many plans to choose from. Which pairs are best is hard to see.

So forget the pairs for a moment. Take one number, say 16. It becomes 4, then 1, then 0. That is three divisions, in any plan. Every number has a fixed count like this, and we can add up the counts of a range.

The picture below does that for the ranges 1 to 2, 4 to 5 and 15 to 16. Watch the count at the end of each range.

<figure data-figure="every-division"></figure>

One operation does at most two useful divisions. So a range can't take fewer operations than half its total, rounded up.

Can we always reach that number? The only danger is a number left on its own, still needing several divisions. The picture below shares the same divisions out. Each column is one operation, and watch that no column gets the same number twice.

<figure data-figure="share-out"></figure>

### Why half is always enough

Fill the top line from left to right, then the bottom line. One number's boxes are side by side in this order. It can meet itself in a column only if it needs more divisions than there are columns, which is more than half the total.

That never happens. The largest number in the range needs the most, and the number just before it needs the same or one fewer. Say the largest needs `d`. Then the two together need at least `2d - 1`, and half of that, rounded up, is `d`. So there are always at least `d` columns, one for each of its boxes.

If the total is odd, one box is left empty. That operation goes last and also picks a number that is already 0.

### Cost

A number up to 10⁹ needs at most 15 divisions. But one range can hold 10⁹ numbers, and there can be 100,000 ranges. The time is O(total length of the ranges × log r), which is far too slow. The space is O(1).

## Totals from blocks of numbers

We don't need each number's count, only the total for a range. And the counts follow a simple pattern:

- 1 to 3 need one division.
- 4 to 15 need two.
- 16 to 63 need three.

Each block starts at a power of 4. Up to 10⁹ there are only 15 blocks. (The count is also how many digits the number has when written in base 4.)

So the total for all the numbers from 1 to `x` has two parts. The blocks that end before `x` are complete, and their totals can be worked out once and stored. In the block that holds `x`, every number needs the same count, so one multiplication does the rest.

The picture below finds the total up to 2, 5, 3, 16 and 14. Blue is read from the table, and orange is multiplied.

<figure data-figure="staircase"></figure>

A total from 1 up to some point is called a prefix sum. Two of them give any range: take the total up to `r`, and remove the total up to `l - 1`. When `l` is 1, nothing comes before it, and that second total is 0.

<figure data-figure="subtract"></figure>

### Where it goes wrong

- **Removing the total up to `l`.** This also removes `l` itself. The range 3 to 4 then counts only 4, and gives one operation where two are needed.
- **Rounding down.** The range 1 to 3 needs three divisions. Half rounded down is one operation, which leaves a number undone. The answer is 2.
- **Halving once, at the end.** Two different ranges can't share an operation. Round up for each query, then add.

### Cost

The table has a fixed size, and each query does a fixed amount of work. That is O(q) time for `q` queries and O(1) space. The sum can pass 14 billion with only two queries, so it needs a 64-bit integer.
