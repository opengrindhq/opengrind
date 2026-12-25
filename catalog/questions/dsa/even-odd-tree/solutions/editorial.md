## Walk level by level

Every level of the tree has its own rule, but the nodes of a level don't link to each other. They are only linked to their parents and children. In the first example, 5 and 9 sit side by side, yet they have different parents.

A slow plan handles one level at a time by starting again from the root. For each level, walk the whole tree and keep only the values at that depth. It is correct. But a tree can be one long chain of 100,000 nodes, and so 100,000 levels. That makes about 10 billion visits.

We can find each level from the one before it instead. Every node below the root is a child of a node one level up. So keep the nodes of the current level in `row`, from left to right. Take them in that order, and add each node's left child, then its right one, to `below`. When `row` is empty, `below` is the next level, already in order, so it becomes the new `row`.

This is breadth-first search, or BFS: finish one level before starting the next. The nodes wait in a queue, a line where the first one added is the first one taken.

Now the checks. Each node needs only two:

- **Odd or even.** The level's number decides. Even-numbered levels need odd values, and odd-numbered levels need even ones.
- **The order.** Compare the value with `prev`, the value just before it on the same level. It must be larger on an even-numbered level and smaller on an odd-numbered one.

One comparison is enough. If 5 is larger than 3, and 9 is larger than 5, then 9 is larger than 3 as well.

The picture below walks the first example, one node at a time. Watch the arrows. Each one is a comparison, and none goes from one level to another.

<figure data-figure="level-check"></figure>

### Equal values are not in order

The values must rise or fall without repeats, so an equal value breaks the level. The picture below shows it. The second 5 is odd, as it should be, but it is not larger than the first. The walk stops there and returns `false`.

<figure data-figure="equal-values"></figure>

So the test that fails a node is `value <= prev` on a level that rises, and `value >= prev` on one that falls. With `<` and `>`, this tree would pass.

### Forget the last value when a level starts

The first node of a level has nothing before it, so it gets only the odd-or-even check. That is why `prev` is cleared at the start of every level.

The picture below shows the walk without that step. A red node is on the level above, yet the first node of the next level is compared with it. No rule asks for that. It passes by luck twice. The third time, it turns down a tree that is fine.

<figure data-figure="carried"></figure>

### Why it's correct

The root alone is a level in left-to-right order. If one level is in order, so is the next, because the parents are read left to right and each adds its left child first. So `prev` always holds the value just before the current one on its level.

If every such pair rises, the whole level rises, and the same goes for falling. So a tree that passes every check is even-odd. A single failed check breaks a rule, so stopping there is safe.

### Cost

Each node is added once, taken once and checked once. That is O(n) time for `n` nodes.

We hold at most two levels at a time, the current one and the next. So the space is O(w), where `w` is the number of nodes on the widest level. In a full tree, the last level holds about half the nodes, so `w` can grow with `n`.
