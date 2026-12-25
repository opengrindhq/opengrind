## Walk with a list of pieces

A node's string holds the whole string of each child. So a closing parenthesis can come long after the opening one, and something has to remember it.

Recursion does this. Ask each child for its string, wrap it in parentheses, and put the node's value in front. But each level copies the text from below it again. On a chain of 10,000 nodes that is hundreds of millions of copied characters. It is also 10,000 nested calls, which can overflow the call stack in some languages.

First, settle which empty pairs matter. The picture below runs a rule that leaves out all of them. Compare the two trees at the last step.

<figure data-figure="missing-pair"></figure>

The first group after a value always reads as the left child. So a node with only a right child needs `()` in front, to hold the left place. A node with only a left child needs nothing extra, because no group follows. A leaf needs no parentheses at all.

### Write from left to right

A node's value is known the moment we reach it. Only what comes after it has to wait. So write the value now, and keep the rest in a list of pieces.

A piece is either text, such as `(`, or a node whose string is still to come. Take the last piece from the list. If it is text, write it. If it is a node, write its value and put its own pieces on the list:

- With a left child: `(`, the left child, `)`.
- With only a right child: `()`.
- With a right child: `(`, the right child, `)`.

We always take the last piece, so the list is a stack. The pieces go on in reverse, which leaves the first one on top.

The picture below runs this on the fourth example. Watch the right child, 9. It waits at the bottom until the whole left side is written.

<figure data-figure="walk"></figure>

### Why it's correct

Read the list from its top down, putting each node's whole string in its place. That is always exactly the text still missing. At the start it is the root, so it is the whole answer. Writing a piece of text removes it from the front. Taking a node replaces it with its value, now written, and the pieces that follow. When the list is empty, nothing is missing.

The easy mistake is to write a group only for a child that exists. On `[9, null, 4]` that returns `9(4)`, but the answer is `9()(4)`.

### Cost

Each node goes on the list once and comes off once. Each node adds at most three pieces of text, and those are also taken once. So this is O(n) time.

The list and the string both grow with the tree. On a chain, every node leaves a `)` waiting until the end. So it is O(n) space.
