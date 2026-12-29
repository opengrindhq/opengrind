## Walk each subtree and check its string

Every node has its own string, and the strings overlap. A letter deep in the tree belongs to the string of every node above it.

The simplest way ignores that. For each node, walk the node and everything below it, children first and in increasing order. Collect the letters, then compare the string with its reverse. The picture below does this for a tree of five nodes.

<figure data-figure="walk-each"></figure>

It is correct, but it reads the same letters again and again. A letter is read once for its own node and once for each node above it. That is O(n · depth) time and O(n) space. In a chain of 100,000 nodes, it comes to about 5 billion letters, which is far too slow.

## One line of letters, then a palindrome scan

The strings of nodes 1 and 2 were already inside the string of node 0, each in one piece. That holds in every tree. The root's string contains the string of every node as one unbroken block.

So we need one line of letters, not `n` strings. Two jobs are left: find each node's block, then check all the blocks quickly.

### Put the nodes in one line

In the line, each node must come after its children, and the children must be in increasing order. This is called post-order. A recursive walk gives it, but a chain of 100,000 nodes can overflow the call stack.

The picture below uses a stack of our own instead, drawn as a pile, and fills the line from its right end. The code appends the nodes to a list and then reverses it, which gives the same line.

<figure data-figure="fill-line"></figure>

A node ends its own string, so its block ends at its own place. The block's length is the number of nodes in its subtree. The next picture goes along the line and marks each block.

<figure data-figure="blocks"></figure>

### Find every palindrome in one scan

Comparing each block with its reverse would still be slow. Instead, find how far the line matches around every middle, once.

A block of two letters has its middle between them. So we put a `#` around every letter, and then every block has a middle character. The radius of an index is how many steps out from it the two sides still match.

Stepping out from every index afresh can take quadratic time. The way out is to reuse what is known. Keep the palindrome found so far that ends furthest right. An index inside it has a mirror index on the other side, whose radius is already known. Watch the purple cell in the picture: it is copied first, and any new match lies past the end of the brace.

<figure data-figure="scan"></figure>

This is Manacher's algorithm. The copy is cut off at the end of the brace, because the mirror says nothing about letters past it. The test `large-random-tree` fails without that cut.

### Look up each block

Place `p` of the line is index `2p + 1` of the text. So a block from place `first` to place `last` has its middle at index `first + last + 1`. Its last letter is `last - first` steps from there. The block is a palindrome exactly when the radius at the middle reaches that letter.

<figure data-figure="lookup"></figure>

The order of the line matters. If children go in from highest to lowest, `example-4` gives `bbaba` for the root, and the answer turns false.

### Cost

Building the line and the blocks takes O(n) time. In the scan, every match past the brace moves its right end forward, and that end never moves back. So the scan is O(n) too, and each lookup is constant work. The total is O(n) time and O(n) space.
