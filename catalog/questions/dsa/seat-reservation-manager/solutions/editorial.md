## Scan for the first free seat

People come and go, so the free seats end up scattered along the row. Each `reserve` must still find the lowest one.

The simplest way is one flag per seat that says whether it is taken. `reserve` checks seat 1, then 2, then 3, and takes the first free seat. `unreserve` clears one flag.

The picture below runs the first example, one call per step. Watch the brace: every `reserve` starts again at seat 1 and passes the same taken seats.

<figure data-figure="scan"></figure>

It is correct, because every lower seat was checked first. But one `reserve` can check the whole row, so it takes O(n) time. Filling 100,000 seats one after another makes about 5 billion checks. `unreserve` is O(1), and the flags take O(n) space.

## Min-heap of given-back seats, plus a counter

There are two kinds of free seat. A new seat has never been taken. The others were taken once and then given back.

The new seats are easy. They are handed out in order, so they are always one unbroken run at the end of the row. A counter holds the first of them, and that one number stands for them all.

The given-back seats come in any order, and we only ever want the lowest. A min-heap does exactly that. It keeps its smallest item in front, and it adds an item or removes the smallest in O(log n).

So which kind goes first? A given-back seat was handed out before, so it is below the counter. **Every given-back seat is lower than every new one.** So `reserve` takes from the heap when it holds anything, and from the counter when it doesn't.

The picture below runs five seats. Seat 1 comes back, then seat 3. Watch the next two reserves: they read only the front of the heap, and the counter never moves.

<figure data-figure="two-sources"></figure>

### Why it's correct

Every free seat is in exactly one place: in the heap, or at the counter or beyond. The heap's front is the lowest of the first kind, and the counter is the lowest of the second. The heap goes first because all its seats are below the counter.

Two near misses break this. The first reuses the latest seat given back, as a stack would. On `give-back-order-trap`, seats 1 and 3 come back in that order, and it hands out 3 while 1 is free.

<figure data-figure="latest-first-trap"></figure>

The second moves the counter back when a seat is given back. The seat is then in both places. On `rewind-trap`, seat 2 is handed out twice in a row.

<figure data-figure="rewind-trap"></figure>

### Cost

Setting up is O(1), since no list of seats is built. Each call does at most one heap operation, so it takes O(log n) time. The heap holds each given-back seat once, at most n of them, so the space is O(n).
