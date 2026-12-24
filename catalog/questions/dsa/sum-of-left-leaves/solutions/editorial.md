## Walk with a side flag

Finding the leaves is easy: a leaf has no children. The hard part is that a leaf can't tell you which side of its parent it is on.

The first idea is to visit every node and add each leaf. The picture below tries that on the fourth example. Watch the last leaf, 8.

<figure data-figure="every-leaf"></figure>

The 8 has no children, just like 4 and 2, so the shortcut adds it. But 8 is a right child. The shortcut returns 14, and the answer is 6.

A node can be asked about its children, but it has no link to its parent. The parent does know: it reaches one child through `left` and the other through `right`. So let the parent pass that fact down when it sends the walk to a child. The fact is a flag, a single true or false: is this node a left child?

Now each node is decided on the spot. Add its value only when both are true:

- it has no children, so it is a leaf;
- its flag is true, so it is a left child.

The walk keeps a stack, a pile where the last entry put on comes off first. Each entry is a node with its flag. The picture below runs this on the same tree. Watch the flag each child waits with, and the note under each node taken.

<figure data-figure="carry"></figure>

Going down one branch before coming back to the next is called a depth-first walk. This one carries one extra fact to each child.

### Why it's correct

Every node except the root is put on the stack once, by its own parent, with the right flag. So every node is checked once, and each check asks exactly what the question asks.

Three slips break it:

- **Adding every leaf** counts the right ones too. On `right-leaf`, `[10, 4, 7]`, it returns 11. The answer is 4.
- **Adding every left child** counts nodes that are not leaves. On `left-chain-small`, where each node is the left child of the one above, it returns 9. The answer is 1.
- **Starting the root's flag at true** makes a lone root count. On `lone-root`, `[7]`, it returns 7. The answer is 0.

### Cost

Each node goes on the stack once and comes off once, with a constant amount of work. So the time is O(n) for `n` nodes.

A right child is taken before its left sibling, so the left one waits. At most about one node waits for each level, which makes the space O(h), where `h` is the height of the tree. The walk is a loop, so a chain of 1,000 nodes can't run out of recursion.
