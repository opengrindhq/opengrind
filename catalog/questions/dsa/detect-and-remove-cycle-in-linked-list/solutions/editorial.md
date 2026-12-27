## Remember every node

A list with a loop has no last node to stop at. From any one node, all you see is a link to another. The loop shows itself only when a link leads to a node you have already passed.

So keep a set of the nodes passed. Walk from the head, and before adding a node, ask whether it is already there. If it is, the link just followed closes the loop.

That link belongs to the node before, so keep that one too. Here it is called `tail`. The picture below walks the fourth example. Watch `node` come back to 40 while `tail` waits on 70.

<figure data-figure="remember"></figure>

The set must hold nodes, not values. The hidden test `equal-values` is six nodes that all hold 5. A set of values would cut after the first one.

Each node is visited once, so this takes O(n) time for n nodes. The set may hold every node, so it takes O(n) space on top of the list. Can we do without it?

## Fast and slow pointers, then cut at the entry

Without a set, we need another way to notice a loop, then a way to find the link that closes it. That takes three short walks.

### Is there a loop?

Send two pointers from the head. `slow` follows one link a step, `fast` follows two. If the list ends, `fast` reaches the end first, as in the second example. There is no loop and nothing to cut.

If there is a loop, both end up going round it. From then on `fast` gains one link on `slow` each step, so it can't jump past, and they meet. In the picture below, the bottom row is the same walk laid flat, one box for each link followed.

<figure data-figure="meet"></figure>

### Why not cut right there?

They meet on 50, somewhere inside the loop. Cutting the link after 50 does stop the loop, but it is the wrong link. Watch what is left.

<figure data-figure="cut-too-soon"></figure>

The link to cut is the one that leads back to where the loop begins. So find that node first.

### Where does the loop begin?

The meeting gives us a distance. `fast` followed twice as many links as `slow`, yet they are on the same node. So its extra links are whole laps of the loop. `slow` followed just as many, so the meeting node is whole laps of links from the head.

Now start `entry` at the head and `meet` at the meeting node. Move both one link a step. `meet` stays whole laps ahead, so the moment `entry` steps into the loop, they are on the same node.

<figure data-figure="find-start"></figure>

This is Floyd's cycle detection, also called the tortoise and the hare. If the way in is longer than the loop, the lead is several laps, and the same argument holds.

### Which link closes it?

Go round the loop once from `entry`, until a node's link leads back to `entry`.

<figure data-figure="cut"></figure>

Start this walk at `entry`, not at the head. From the head, the first link to 40 is the one from 30, on the way in. Cutting that would lose the whole loop. The hidden test `middle-entry` catches it.

A node that links to itself needs no special case. `entry` is then the last node too, and its own link is cut. If the loop begins at the head, the pointers first meet on the head, and the second walk takes no steps.

### Cost

`slow` meets `fast` before it has gone more than once round the loop, so the first walk takes at most n steps. Finding the start and going round the loop take at most n steps each. That is O(n) time. It keeps only a few pointers on top of the list, so O(1) extra space.
