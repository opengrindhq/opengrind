## Answer the children first, then combine

We want the answer at the top, but the top holds only an operation. The true and false values sit at the bottom, in the leaves.

It is tempting to read just the top node and its two children. A 0 is false, so perhaps any other number can count as true. The picture below tries this on the test `inner-node-trap`. Watch the AND node.

<figure data-figure="numbers-as-answers"></figure>

The 3 was never an answer. It says what to do with two other answers, and nobody had worked those out yet.

So a node has to wait for its children. A leaf waits for nothing, because its number is its answer. Any other node needs one true or false from each child, and then it applies its own operation:

1. If the node is a leaf, its answer is whether it holds 1.
2. Otherwise, get the left child's answer, then the right child's answer.
3. For a 2, answer left OR right. For a 3, answer left AND right.

Step 2 is the same question asked about a smaller tree. So the function calls itself on each child, which is recursion. It stops at the leaves.

The picture below runs it on the fourth example. Watch the words appear from the bottom up. Each parent reads two words and looks no deeper.

<figure data-figure="hand-up"></figure>

Visiting both children before their parent is called a post-order walk, a kind of depth-first search.

### Why it is correct

A leaf's answer is right by definition. Any other node combines two answers that are already right, using its own operation. So its answer is right too, all the way up to the root.

### The traps

- **Returning as soon as the left child is true.** One true settles an OR, but an AND still needs its right side. On `and-left-true-right-false`, the tree `[3, 1, 0]`, that mistake returns true. The answer is false.
- **Forgetting that the root can be a leaf.** On `lone-false` the tree is one node holding 0. Code that asks for its children fails, because there are none.

You may skip the right child when the left one settles the node: a true under an OR, or a false under an AND. That saves work on some trees. In the worst case every node is still visited.

### Cost

**Time** is O(n) for n nodes. Each node is worked out once, with constant work.

**Space** is O(h), where h is the height of the tree, for the calls still waiting on a child. With up to 1000 nodes the tree can be 500 levels deep. When both sides of every node are about the same size, h is only about log n.
