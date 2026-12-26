## Take one place at a time, in both trees

You hold a node of one tree and must return a node of another. The two trees have no link between them. What they share is their shape.

A first idea uses that in two passes. Search the original for the target and write down the turns, such as right, then left. Then make the same turns in the clone. This works. It checks each node of the original once, then goes down the clone once. But it keeps a list of turns and undoes them each time a branch fails.

A second idea searches the clone for the target's value. Here every value is different, so it works too. It breaks as soon as two nodes hold the same value, because the first match may be the wrong one.

The insight: make every turn in both trees at the same moment. Then the clone's node is already in your hand when you reach the target. This saves no time over the first idea, and its memory grows the same way. What goes is the second pass and the undoing of turns. Like the first idea, it never compares values.

Call the two nodes in one place a **pair**. A stack holds the pairs still to take. A stack is a pile: the last pair added is the first one taken off. It starts with the two roots. Take a pair. If it is empty, skip it. If the original's node is the target, return the clone's node. Otherwise add the two left children as one pair, then the two right children as another.

The picture below runs it on the test `trap-left-first`. The original is `[6, 2, 8, null, 4, 7]` and the target is 7. Watch 2 wait in both trees while the walk is under 8.

<figure data-figure="pair-walk"></figure>

It is correct for two reasons. The roots share a place, and each turn is the same in both trees, so the two nodes of every pair share a place. And every child is added, so every node of the original is taken unless the walk finds the target first. The target is in the original, so it is found.

"Is the target" means the same node object, not an equal value. That is why repeated values would do no harm.

The trap is to follow one branch and forget the other. The search below goes right only when there is no left child. It fails the same test, because 6 has a left child and the target is on the right.

<figure data-figure="one-branch"></figure>

Two smaller slips. Returning the original's node fails every test, since the answer must belong to the clone. And a missing child has no children of its own, so skip an empty pair before you read from it.

This walk goes down one branch before it comes back for another, which is called **depth-first**.

**Time** is O(n), where n is the number of nodes in the original. Each node is taken at most once, and each adds two pairs. **Space** is O(h), where h is the height, the number of levels. Each time the walk goes down a level it leaves at most one pair waiting. On a tree that is one long branch, h can be n.
