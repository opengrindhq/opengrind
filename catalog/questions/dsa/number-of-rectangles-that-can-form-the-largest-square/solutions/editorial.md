## List every side, then count

A rectangle has two sides, but a square has only one length. So which number matters for each rectangle?

The square must fit both ways. In a rectangle 8 long and 3 wide, a square of side 4 is already too wide. The largest square has side 3, the shorter of the two sides.

That turns each rectangle into one number. The picture below cuts the square from each rectangle of the first example. Watch the blue square stop at the shorter side.

<figure data-figure="cut-squares"></figure>

Now the question is about a plain list: how many times does its biggest number appear? Find the biggest number. Then read the list again and count the sides equal to it.

<figure data-figure="count-sides"></figure>

Two sides equal 7, so the answer is 2.

This takes O(n) time for `n` rectangles: each one is read a fixed number of times. The list holds one number per rectangle, so it takes O(n) space. The time can't be improved by much, because every rectangle has to be read. The list can go.

## Track the best side in one pass

Why did we keep the list? We had to know the biggest side before counting. But a side that is already beaten can never count again, whatever comes later. So we never need to look back at it.

Two numbers are enough: `best`, the biggest side so far, and `count`, how many rectangles have it. For each rectangle, work out `side`, the shorter side, and compare:

- `side` is bigger than `best`: every earlier rectangle is now too small. Store the new `best` and set `count` to 1.
- `side` equals `best`: one more rectangle counts, so add 1.
- `side` is smaller: this rectangle can't count, so change nothing.

The picture below runs this on the same example. Watch the green boxes: when side 7 beats side 3, the old box goes and a new one starts.

<figure data-figure="one-reading"></figure>

Keeping the biggest value seen so far while you read a list once is called a running maximum. Here it carries a count with it.

### Why it is correct

After each step, `count` is the number of rectangles read so far whose side equals `best`. The three cases above keep that true. After the last rectangle, "so far" means all of them, so `count` is the answer.

The easy mistake is in the first case: storing the new `best` but not resetting `count`. The picture below shows it on `[[2, 9], [2, 7], [5, 8]]`. The two rectangles of side 2 are still in the count, so the code returns 3. The answer is 1.

<figure data-figure="old-count"></figure>

### Cost

Each rectangle takes one `min` and at most two comparisons, so the time is O(n). Only `best` and `count` are kept from one rectangle to the next, so the space is O(1).
