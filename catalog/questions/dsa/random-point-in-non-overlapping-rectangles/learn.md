## Pattern

Give every covered point one number, draw a number at random, and find the rectangle that holds it with prefix sums and a binary search.

## Key insight

A random number below the total is equally likely to be any of them. If each covered point has exactly one number, each point is equally likely too. A rectangle then comes up as often as it has points. Its numbers end just below its running total, and the totals only grow.

## Questions that lead there

1. Show `question`. How many points does each rectangle cover? Count the edges as well. If they leave them out, show `edges`.
2. What would you choose from if there were only a few points? Show `list`, then step through it. How long does the list get for a hundred of the largest rectangles?
3. Suppose you choose a rectangle first, then a point in it. Is that fair? Show `uneven` after they answer.
4. Show `numbers`. If each covered point has its own number, what do you draw, and from which range?
5. You know the rectangle and the offset. Which point is it? Show `place`, and let them work out offset 6 before the last stage.
6. How do you find the rectangle that holds a number? Show `scan`, then step through it.
7. Which work is the same on every pick? What could you store once?
8. The totals only grow. You look at a middle total and it is above `r`. What can you rule out? What if it is not above `r`? Show `search`.
9. Show `pick`, then step through it. On the second pick `r` equals a total. Which rectangle holds it?

## Traps

- **Choosing a rectangle first.** Ask: "How often should a rectangle of 4 points come up beside one of about 4 million?" Let them run `lopsided`.
- **Leaving out the top and right edges.** Ask: "Is a point on the top edge covered?" Let them run `perimeter-trap`.
- **Stopping at an equal total.** Ask who holds number 3 when the totals are 3 and 7. In `example-2` it is the second rectangle. Let them run `perimeter-trap`.

## Prerequisites

- Drawing a random integer in a range.
- Integer division and remainder, to turn an offset into steps up and across.
- A running total over a list.
- Binary search for the first value that meets a condition.
