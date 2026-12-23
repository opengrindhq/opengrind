## Remember each node's step

A list with a loop never ends, so you can't walk to the end and count. The loop shows itself only when you reach a node you have passed before. And by then you have also counted the nodes that lead into it.

So number the nodes as you go. Walk from the head, and store each node in a table with the step at which you first reached it. Before storing a node, look it up.

The first node you find there is where the loop begins. Between its two visits, you went round the loop exactly once. So the loop's length is the step now minus the step stored.

The picture below runs this on the fourth example. Watch the table: the answer appears the moment `node` is back on 30.

<figure data-figure="step-numbers"></figure>

The table must hold the nodes, not their values. The hidden test `repeated-values-trap` is the list 1, 2, 1 with no loop. A table of values stops at the second 1 and returns 2, but the answer is 0.

Each node is stored once, so this is O(n) time for n nodes. The table may hold every node, so it is O(n) space. Can we do without it?

## Meet, then count around the loop

If we had just one node that is surely in the loop, counting would be easy. Leave a marker on it, walk round until you are back, and count. The hard part is finding that node without a table.

Send two pointers from the head. `slow` follows one link a step, and `fast` follows two. If the list has a loop, both end up going round it. Once both are in, `fast` comes up behind `slow`, one link nearer each step. So it can't jump past, and they must meet. Where they meet is a node in the loop.

The picture below runs this on the same example. Watch the blue boxes, the gap `fast` still has to close.

<figure data-figure="meet"></figure>

They met after 4 steps, and this loop holds 4 nodes. It is tempting to return the steps, but that only works when the way in is no longer than the loop. The next picture runs that mistake on the hidden test `long-tail-trap`.

<figure data-figure="steps-to-meet"></figure>

So count the loop on its own. Leave `slow` where it is, and send `node` round one link at a time until it is back, counting each node it lands on.

<figure data-figure="count"></figure>

`node` leaves the meeting node with its first link, so `length` starts at 1. If a node links to itself, `node` is back at once and the answer is 1.

Two pointers at different speeds are known as Floyd's cycle detection, or the tortoise and the hare.

### When there is no loop

Then `fast` reaches the end, and the answer is 0. The picture below shows it on the second example.

<figure data-figure="run-off"></figure>

The code checks `fast` and then `fast.next` before each move, because `fast` can stop on the last node or run off the end. The two 6s don't matter: the code compares nodes, never values.

### Cost

`slow` takes at most n steps before they meet, since `fast` closes the gap within one trip round the loop. Counting takes one more trip. That is O(n) time. It keeps three pointers and a counter, so it is O(1) space.
