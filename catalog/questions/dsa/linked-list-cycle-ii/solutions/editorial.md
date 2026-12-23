## Look back along the walk

A list with a loop has no end, so you can't walk to the end and look at the last link. All you see is one node after another. The loop shows itself only when you reach a node you have passed before.

So check for that at every node. Walk from the head. At each node, start a second walk from the head and compare the node with every one passed before it. The first node that matches is the one reached twice first. That is where the loop begins.

The picture below does this on the fourth example. Watch the blue nodes: each step has one more to compare, until the match.

<figure data-figure="look-back"></figure>

It is correct, because it checks exactly what the question asks. But the second walks add up: for 10,000 nodes that is about 50 million comparisons. It takes O(n²) time for n nodes, and O(1) space.

## Remember every node

The second walk only answers "have I passed this node?" A set answers that in about constant time. So put each node in a set as you pass it, and ask the set first.

<figure data-figure="remember"></figure>

The set must hold the nodes, not their values. The hidden test `repeated-values-no-loop` holds 1, 2, 1, 3, 2 and has no loop. A set of values stops at the second 1 and calls it a loop.

Each node is visited once, so this is O(n) time. The set may keep every node, so it is O(n) space. Can we do without it?

## Two runners, then a restart

Send two pointers from the head. `slow` follows one link a step, and `fast` follows two. If the list ends, `fast` reaches the end first. If it has a loop, both end up going round it. From then on `fast` gains one link on `slow` each step, so it can't jump past, and they meet.

In the picture below, the top row is the list. The bottom row is the same walk laid flat, one box for each link followed. Watch how far apart the pointers are on it when they meet.

<figure data-figure="meet"></figure>

They meet on 50, but the loop begins at 30. Returning the meeting node is the usual mistake, and the hidden test `meeting-point-trap` catches it.

What the meeting does give us is a distance. `fast` has followed more links than `slow`, yet both are on the same node. So the extra links are whole laps of the loop. `fast` took twice as many links as `slow`, so `slow` took as many links as those extra ones. That puts the meeting node whole laps of links from the head.

Now put `slow` back at the head and leave `fast` where it is. So `fast` is still whole laps ahead. Move both one link a step, and that lead never changes.

<figure data-figure="restart"></figure>

This is known as Floyd's cycle detection, or the tortoise and the hare.

### Why they meet at the beginning

While `slow` is on the way in, it is outside the loop and `fast` is inside, so they can't meet. The moment `slow` enters the loop, `fast` is whole laps ahead of it. Whole laps ahead of a node on the loop is that same node. So their first meeting is where the loop begins.

The lead may be several laps. That happens when the way in is longer than the loop, as in the hidden test `loop-in-middle`. Nothing changes. If the loop begins at the head, they meet there in the first part, and the second part takes no steps.

### When there is no loop

The second example is 7, 4, 9, 2, 6 with no link back. `fast` goes to 9, then to 6, the last node. Its link is empty, so the answer is nothing and `slow` never goes back.

The loop checks `fast` and then `fast.next` before each move. That also covers the empty list and a list of one node.

### Cost

They meet before `slow` has gone more than once round the loop, so the first part takes at most n steps. The second part takes one step for each node on the way in. That is O(n) time. Two pointers are all it keeps, so it is O(1) space.
