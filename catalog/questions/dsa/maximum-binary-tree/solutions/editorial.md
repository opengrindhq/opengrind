## Split at the largest value

The rules say what the tree looks like, but not how to find each node quickly. Every node is the largest value of some piece of the list. We have to find those pieces.

The simplest way follows the rules as written. Scan the whole list for the largest value and make it the root. Everything before it is one piece, and everything after it is another. Treat each piece the same way, and skip an empty one.

The picture below builds the third example. The brace marks the piece being scanned. Watch how often the same value is scanned again.

<figure data-figure="split"></figure>

It is correct because it does exactly what the rules say. The scans are what it pays for. Building five nodes read twelve values: 1 alone was read four times.

On a list that only rises, the largest value is always last, so each piece is just one shorter. For 1,000 values that is 1,000 + 999 + … + 1, about half a million reads. So the time is O(n²) at worst, and O(n log n) when the pieces split evenly. The tree and the pieces still waiting take O(n) space.

That is fast enough for these limits. But we can read each value once.

## Monotonic stack

Read the list from left to right, and keep a correct tree for the values read so far. What does a new value change?

It is the last value read, so everything it changes is just before it. The smaller values right before it, back to the first larger one, all belong on its left side. Nothing further back moves.

So we only need the nodes that a later value could still move. Call a node open until a larger value arrives after it. Among open nodes, each later one is smaller, or it would have closed the one before. The newest is the smallest, and it is the first we must check. That is a stack: we add and remove only at the top.

For each new value:

1. Pop every smaller node. The last one popped becomes the new node's left child.
2. If a node is still on the stack, the new node becomes its right child.
3. Push the new node.

The picture below runs this on the same list. Compare the stack with the tree: the open nodes are the root and its chain of right children. Then watch 8 arrive, take off 1 and 3, and take 3's place.

<figure data-figure="one-pass"></figure>

A stack whose values always fall, or always rise, is called a monotonic stack.

### Why the links are right

Popped nodes come off from smallest to largest. They were already linked, each as the right child of the one below it. So the last one popped is the largest, and it brings the others along. All of them came before the new value, so the left side is right.

The node left on top is larger and came earlier. The new value is the largest one after it so far, so it is that node's right child. When the list ends, the bottom node has met nothing larger. It is the root.

Two slips are common. The first is popping only once, with an `if` in place of the loop. On `[5, 3, 9]`, 9 takes off 3 but leaves 5 below it, so 5 wrongly stays the root.

The second is keeping the first popped node. On `[9, 5, 3, 10]`, that hangs 3 under 10, and 9 and 5 are lost.

### Cost

One value can pop many nodes. But each node is pushed once and popped at most once, so the whole pass is O(n) time. The stack and the tree hold at most n nodes each, so space is O(n).
