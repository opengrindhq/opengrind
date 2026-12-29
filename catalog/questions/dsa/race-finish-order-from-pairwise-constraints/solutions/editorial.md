## Place free racers one at a time

One finishing order that fits is not enough. We also have to know whether a second one fits, or whether none does.

The simplest way is to try every order and count the ones that keep all the pairs. But 10 racers already have over 3 million orders. We need to see that a place has no choice without trying the choices.

Look at first place. Whoever takes it can't have anyone who must finish ahead. The same holds for each later place: the next racer can't still be waiting for an unplaced one.

So call a racer **free** when everyone who must finish ahead is already placed. **Only a free racer can take the next place.** If exactly one racer is free, that place is forced.

To know who is free, keep a count for each racer: how many pairs still have an unplaced racer ahead. Placing a racer lowers the count of everyone behind. A count that reaches zero means a new free racer.

The picture below fills the order for the first example. Watch the counts: each placement before the last brings exactly one of them to zero.

<figure data-figure="forced-line"></figure>

This is a topological sort, an order in which every arrow points forward. Building it from counts is known as Kahn's algorithm. Here it also has to notice choices, so we keep one flag, `forced`.

### Two racers free at once

Checking only the start is not enough. In the next picture racer 0 must finish first, but that frees racers 1 and 2 together.

<figure data-figure="two-free"></figure>

Neither of the two waits for the other, not even through a chain of other racers. So either can go next. The same holds when three or more are free. If the pairs don't contradict each other, each choice leads to a full order, and at least two orders fit.

### Why we don't stop at a choice

That "if" matters. Two free racers tell us the order isn't forced, but the pairs further down may still contradict each other. Then no order fits, and the answer is 0, not 2.

The fourth example does exactly this. So we note the choice and keep placing. Watch what is left when nobody is free.

<figure data-figure="stuck-loop"></figure>

When nobody is free, every racer left waits for another one left. Follow those waits back and you must meet some racer twice. That is a loop, so no order fits.

### Reading the answer

The order of the checks at the end comes from this:

1. Fewer than `n` racers placed: the pairs contradict, so return status 0.
2. All placed, but some place had a choice: return status 2.
3. All placed and every place forced: return status 1 with the first and last racer placed.

A repeated pair does no harm. It adds two to the count and is stored twice, so placing the racer ahead takes both away. A racer in no pair counts zero from the start, so it is free at once.

### Cost

Let `p` be the number of pairs. Each racer is placed at most once. Each pair is read once to raise a count and at most once to lower it. That is O(n + p) time. The stored pairs and the counts take O(n + p) space.
