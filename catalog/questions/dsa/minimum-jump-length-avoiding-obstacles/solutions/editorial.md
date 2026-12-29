## Divide every obstacle by each jump length

One jump length makes many landings, and a single bad one rules it out. We need the smallest length with no bad landing at all.

The simplest plan is to try lengths 1, 2, 3 and so on, and return the first that works. So how do we test one length?

Jumps of 3 land on 3, 6, 9: every position that 3 divides evenly. They hit an obstacle at 9, because 9 ÷ 3 leaves nothing over. They pass over 4, because 4 ÷ 3 leaves 1. So divide each obstacle by the length. A remainder of 0 means the length is blocked.

The picture below does this on the first example. Watch for a red 0: it ends its row.

<figure data-figure="every-division"></figure>

This is correct, but one length can need a division for every obstacle. With 100,000 obstacles and up to 10,000 lengths to try, that can reach a billion divisions. It is O(n × M) time, where M is the largest obstacle, and O(1) space.

## Check the multiples of each jump length

The slow part is asking every obstacle about every length. Turn the question around: walk along the landing spots, and ask whether each one holds an obstacle.

A long jump makes few landings, so it needs few checks, however many obstacles there are. To make each check fast, first put the obstacles in a hash set. It tells us in about constant time whether a position is in it.

The landing spots of a length are its multiples: the length, twice the length, three times the length. For each length, visit them in order. Stop at the first obstacle, or once we are past the largest one.

The picture below runs this on the first example. Watch how few cells of each row are tinted.

<figure data-figure="hops"></figure>

### Why it's correct

A length is rejected only when it really lands on an obstacle. It is accepted only after every landing up to the largest obstacle was free. We try lengths from 1 upward, so the first one accepted is the smallest.

The search always ends. A length one more than the largest obstacle passes them all in a single jump.

We can't skip lengths with a binary search. In the first example 5 works, but the longer length 9 lands on 9. One length working says nothing about the next.

### The first landing counts too

The first landing is the jump length itself, so an obstacle there blocks the length. It is easy to write a check that misses it. The picture below runs such a version on `obstacles = [2, 3]`.

<figure data-figure="first-landing"></figure>

It returns 2, but the answer is 4. The largest obstacle needs the same care: stop only when you are past it, not when you reach it.

### Cost

Length 1 makes at most M landings, length 2 at most M ÷ 2, length 3 at most M ÷ 3. The sum M + M/2 + M/3 + … is about M log M. For M = 10,000 that is 93,668 landings in all, not a billion.

Building the set takes one pass over the n obstacles. So the time is O(n + M log M), and the set takes O(n) space.
