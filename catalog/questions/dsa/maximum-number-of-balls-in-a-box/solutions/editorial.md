## Fill one box at a time

The rule for one ball is easy. The hard part is that balls sharing a box can be far apart. In the first example, balls 2 and 11 share box 2, with eight balls between them.

First, one ball. To add up its digits, divide the number by 10. The remainder is the last digit, and the rest is what is left to add. Repeat until nothing is left. The picture below does this for balls 199 and 200, the fourth example. They are neighbours, but their boxes are far apart.

<figure data-figure="digit-sum"></figure>

Now the simplest way to count. Pick box 1, go through every ball, and keep the ones whose digits add up to 1. Then do the same for box 2, box 3 and so on. Stop when every ball has a box, and return the largest count.

The picture below runs this on the first example. Each step fills one row of the grid. Watch how many cells get shaded for each ball found.

<figure data-figure="one-box"></figure>

It is correct, because every box that holds a ball gets counted. The waste is in the reading. The digits of ball 12 are added up nine times, once for each box, and they give 3 every time.

### Cost

Call the number of balls `n`, the largest ball `m`, and the highest box used `s`. We make `s` passes over `n` balls, and one digit sum takes one step per digit, about log m. That is O(n s log m) time. For balls 1 to 100,000, the highest box is 45, so we work out 4.5 million digit sums. The list of balls in one box takes up to O(n) space.

## Tally each ball's box

A ball's digits have only one sum. So one digit sum tells us the ball's box, and rules out every other box for it.

That means we can go through the balls once. We keep a count for every box. For each ball, work out its box and add one to that box's count.

In the picture below, each step settles a whole column. The ball's own box turns green and the rest of the column is crossed out. Watch box 2 when ball 11 arrives. Its count already includes ball 2, so nothing is read again.

<figure data-figure="tally"></figure>

Keeping a count for each possible value is called counting, or a frequency array. The box number is the index into the array.

### Why nothing is missed

Every ball adds one to exactly one count. So at the end, each count is the number of balls in that box. Counts only go up. The biggest value any count ever reached is therefore the biggest count at the end, and we can update `best` as we go.

The top ball needs care. The range includes `high_limit`, so the loop must too. With balls 1 to 20, box 2 holds balls 2, 11 and 20. A loop that stops at 19 returns 2, but the answer is 3.

### Cost

We work out one digit sum for each ball, so this is O(n log m) time. For balls 1 to 100,000 that is 100,000 digit sums, 45 times fewer than before.

Each digit is at most 9, so no box number is above 9 times the number of digits in `high_limit`. The array has one place for each box up to that. For a limit of 100,000 that is 55 places at most, however many balls there are. So the space is O(1).
