## Move one unit at a time

We can see that the units must flow from the large boxes to the small ones. What is hard to see is how many moves that takes in total.

The direct way is to do it. Find the largest box and the smallest box, move one unit between them, and count. Stop when all the boxes are equal.

The picture below runs this on five boxes, with one cell for each unit. Orange is the place a unit left, and blue is where it arrived.

<figure data-figure="one-unit"></figure>

No unit ever moves twice, so no move is wasted and the count is right. But it takes about `n² / 4` moves, and each one scans all `n` boxes. That is O(n³) time, far too slow for 10,000 boxes. The row itself takes O(n) space.

## Add up the excess above the final number

We don't need to play the moves out if we know where they end.

A move never changes the total, so every box ends on the average. Pair the first box with the last one, the second with the second to last, and so on. Each pair holds `2n`, so the average is `n`. With five boxes, 1 + 9 and 3 + 7 are both 10, and the middle box holds 5.

Now look only at the boxes above `n`. **Each of them must lose everything above `n`, and one move takes one unit from one box.** So the answer is the sum of what they hold above `n`, their excess.

In the picture below, each cell is one unit. Watch the orange ones above the line, since only they are added up.

<figure data-figure="give-away"></figure>

### Why it is the fewest

Every excess unit has to leave its box, and a move takes out only one unit. So no plan can use fewer moves than the excess.

That many is also enough. The total is fixed, so the room below the line is exactly as large as the excess above it. Send each excess unit straight to a box with room, and it never moves again.

Don't add the short boxes as well. A unit leaving one box and arriving in another is one move. Counting both ends gives 12 for five boxes, not 6.

### Cost

One pass over `n` boxes takes O(n) time. The code works out each box from its position, so it takes O(1) space.

## Use the closed form

The excesses follow a pattern, so we can add them without a loop. For an even `n` they are 1, 3, 5 and so on, up to `n - 1`.

The picture below bends each of them into a corner and packs the corners together. Step through it to see the shape they fill.

<figure data-figure="even-row"></figure>

They fill a square with side `n / 2`, so the answer is `n × n / 4`.

For an odd `n` the excesses are 2, 4, 6 and so on, up to `n - 1`. The same packing gives a rectangle that is one column wider than it is tall.

<figure data-figure="odd-row"></figure>

Its sides are `(n - 1) / 2` and `(n + 1) / 2`, and their product is `(n × n - 1) / 4`. An odd square always leaves 1 when divided by 4, so this is `n × n / 4` rounded down. One formula covers both cases, and it gives 0 for a single box.

The order matters. Halving `n` first and squaring the result loses the last column. For `n = 7` that gives 9, but the answer is 12.

### Cost

One multiplication and one division: O(1) time and O(1) space. The largest product is 100 million, which fits in a 32-bit integer.
