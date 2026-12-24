## Build each path as a string

A path's number is finished only at its leaf. By then we have passed the nodes above it, and a node has no link back up. So we must bring the digits along on the way down.

The plainest way is to carry them as text. A child's text is its parent's text with the child's digit written after it. At a leaf, read the text as a number and add it to the total. Leading zeros drop out on their own.

One walk visits every node. A stack holds the nodes still waiting, each with its text. The last one put on comes off first.

<figure data-figure="write-text"></figure>

### Know a leaf when you see one

A leaf has no children at all, so check both sides. It is tempting to check only the left. The picture below tries that; watch the node with only a right child.

<figure data-figure="early-stop"></figure>

One number is cut short, and the total is wrong. The test `right-only-trap` catches this too: the tree is 1 with only a right child 2. The shortcut returns 1, and the answer is 12.

### Cost

Every node copies its parent's whole text. With `n` nodes, and `h` nodes on the longest path, that is O(n × h) time. In a chain of 1000 nodes, the texts add up to 500,500 digits.

The stack holds at most about one waiting node per level. Each carries up to `h` digits, so the space is O(h²).

## Carry the number down the tree

We copy the text only to put one digit after it. A number can do that without a copy: multiply by 10, then add the digit. So 43 followed by 6 is 43 × 10 + 6 = 436.

That means a node's number needs only two things: its parent's number and its own digit. In the picture below, watch the right-hand tree fill in, one sum per node. Both children of node 3 start from the same 43.

<figure data-figure="one-sum"></figure>

Going down one branch before coming back for the next is called depth-first search. The walk is the same as before. Only what travels with each node has changed.

### Why it's correct

The root's number is its own digit, which is right. If a parent's number is right, so is its child's, because the child adds one digit at the end. So every node's number is right, all the way down.

Every node goes on the stack once and comes off once. So each leaf adds its number exactly once, and no other node adds anything.

### Traps

The order matters: the digit nearest the root counts the most. If you give the lower digits the larger places, every number reads backwards. On `digit-order-trap`, the tree 1 with children 2 and 3, that returns 21 + 31 = 52. The answer is 12 + 13 = 25.

Adding at every node is wrong too. On `left-chain`, a path of 1, 2, 3, that gives 1 + 12 + 123 = 136 in place of 123.

### Cost

Each node takes one multiplication and one addition, so the time is O(n).

Each waiting node now carries one integer. The stack holds at most about one waiting node per level, so the space is O(h). A walk written with recursion works too, and also needs O(h) space. But a chain of 1000 nodes means 1000 nested calls, which can pass Python's default limit.
