## Simulate each box

One range is easy to apply, and one query is easy to answer. The trouble is that there can be 100,000 of each, and any of them may need the whole row.

Start with the direct way. For each range, add a coin to every box it covers. The picture below runs this on the fourth example, `ranges = [[1, 4], [1, 3], [2, 6]]` with 7 boxes. Each blue box is one write.

<figure data-figure="fill-every-box"></figure>

Then, for each query `x`, look at every box and count the ones with at least `x` coins.

<figure data-figure="check-every-box"></figure>

It does exactly what the question says, so it is correct. But it repeats itself twice. One range writes the same coin over and over, and each query looks at the same boxes again.

With `m` ranges and `q` queries, that is O(m × n + q × n) time. At the largest sizes, each half can take 10 billion steps. The coins take O(n) space.

## Mark the ends and count totals

Take the two repeats one at a time.

### Two marks for each range

Read the row from left to right. A range changes the number of coins in only two places: it adds one where it starts, and drops one just past its end. In between, each box gets the same coin as the box before it.

So write only those changes. Add 1 at `left`, and take 1 away at `right + 1`. In the picture below, watch the second step, where another range starts at the same box.

<figure data-figure="two-marks"></figure>

An array of changes like this is called a difference array. It has one spare box, because a range that reaches the last box stops just past it.

### One walk, one tally

To get the coins back, walk the row and add up the marks. The total at a box is the number of ranges that have started and not yet ended. Those are exactly the ranges that cover it.

A query never asks which boxes hold the coins, only how many do. So we don't keep each box's total. We keep a tally, `freq`: how many boxes hold exactly 0 coins, exactly 1, and so on.

<figure data-figure="walk-and-tally"></figure>

### From exactly to at least

The queries ask for at least `x`, and the tally says exactly `x`. A box with at least `x` coins has exactly `x`, or it has at least `x + 1`. So if we already know the count for `x + 1`, one addition gives the count for `x`.

That is why the picture below fills the row from the most coins down.

<figure data-figure="count-from-top"></figure>

Adding up from the end like this is called a suffix sum. Now each query reads one number.

<figure data-figure="look-up"></figure>

### Where it goes wrong

- **Reading the tally as the answer.** On the test `nested-ladder`, the boxes end with 1, 2, 3, 4, 3, 2 and 1 coins. All 7 hold at least 1, but only 2 hold exactly 1.
- **Sizing the tally by the boxes.** Coins are counted by ranges, not by boxes. In `more-ops-than-boxes`, 5 ranges over 2 boxes put 5 coins in each. So `freq` needs a place for every count from 0 to `m`.
- **Reading past the end.** A query can be far larger than `m`. No box can hold that many coins, so the answer is 0 and nothing is read.

### Cost

Each range makes two writes. The walk visits each box once. The pass over the tally takes `m + 1` additions, and each query is one read. Together that is O(n + m + q) time.

The marks take `n + 1` places, and the two rows of counts take `m + 2` each. So it takes O(n + m) space, apart from the answers.
