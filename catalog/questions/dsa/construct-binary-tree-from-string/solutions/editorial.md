## Split the text into its groups

The string mixes every level of the tree. After `5(` comes a child of 5, but the next `)` may close something far deeper.

One fact makes it manageable: the text inside a group is itself a whole tree. So the same steps can build every node.

1. The number in front is the node's value.
2. Count up at each `(` and down at each `)`. When the count returns to 0, an outer group has ended.
3. Build the left child from the first group's text and the right child from the second's. An empty text means no child.

The picture below splits example 4. Watch 14: it is read in the top box, in the box under it, and in its own.

<figure data-figure="split"></figure>

This is correct, but a deep node's text is read again for every node above it. Say the string has `n` characters and the tree has `h` levels. That is O(n × h) time. The texts kept while the calls wait can take O(n × h) space too.

A string of 30,000 characters can hold a chain of about 10,000 nodes. Splitting it reads roughly 150 million characters. A chain that deep can also use up the call stack.

## Read left to right with a stack of open nodes

The splitting reads ahead to find where a group ends. We don't need to know that yet. We only need the parent of the next number.

Call a node open until the `)` of its group is read. **The parent of the next number is always the innermost open node.** So keep the open nodes in a row, innermost last, and beside each one how many of its two sides are used.

- **A number** makes a node. It goes on the parent's left if no side is used, otherwise on its right. That uses a side. The new node then joins the end of the row.
- **`(`** changes nothing. The number after it does the work.
- **`()`** uses up a side and makes no node.
- **`)`** finishes the last node in the row, so it leaves.

The first number has no parent, so it is the root. Nodes join and leave only at the end of the row, so the row is a stack.

The picture below runs the same string. Watch the empty pair: it changes only a count, and that count sends 14 to the right.

<figure data-figure="open-nodes"></figure>

### Why the parent is always right

Groups never overlap: one is either inside another or apart from it. So the group that opened last is the first to close. When a `)` arrives, the node that leaves is the one whose group just ended. The nodes that stay are exactly those whose groups we are still inside, and the last of them is the parent.

### Traps

An empty pair must use up a side. Skip it, and `4()(9)` puts 9 on the left of 4 instead of the right.

A minus sign is part of the number after it. Drop it, and `5(-2)(-3)` gives 2 and 3.

A value may have several digits, so read digits until something else appears.

### Cost

Each character is read once. Each node joins the stack once and leaves at most once. That is O(n) time. The tree itself takes O(n) space, and so can the stack when the tree is one long chain. There is no recursion, so a deep tree can't use up the call stack.
