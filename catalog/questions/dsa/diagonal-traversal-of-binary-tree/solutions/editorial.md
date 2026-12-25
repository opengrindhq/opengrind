## Breadth-first search with a bucket for each diagonal

Nodes on one diagonal can sit in different halves of the tree. In the first example, 13 hangs on the far right, yet it shares a diagonal with 3 on the left. No single path from the root collects a whole diagonal.

### Start with a number on every node

The rule works from the top down. The root has 0, a right child keeps its parent's number, and a left child gets one more. So a node's number is how many left steps lead to it.

The simplest plan lists every node with its number, level by level, left to right. Then it reads that whole list once for each diagonal and keeps the matches.

The answer is right, but each read passes over every node. With `n` nodes and `d` diagonals that is `n × d` checks. A straight chain of 100,000 nodes, each a left child of the last, has 100,000 diagonals, so it takes 10 billion checks.

### Sort nodes into buckets as you meet them

A node's number is known the moment the walk reaches it. So put its value straight into a bucket, a list kept for that one diagonal. One walk fills them all, and nothing is read twice.

The walk uses a queue, where the first node in is the first out. Each entry holds a node and its number. Taking a node adds its children at the back. This level-by-level walk is called breadth-first search, or BFS.

The picture below runs it on the first example. Watch 13 arrive in the bucket that 3 opened.

<figure data-figure="fill-buckets"></figure>

### Why it is correct

Each number comes from the parent by the rule in the question, so every node lands in the right bucket. The queue gives higher nodes first, and left before right at the same depth. So when a node joins a bucket, every node already there should come before it. The buckets need no sorting inside.

### Why the order of the walk matters

A depth-first walk goes all the way down one side before the other. It gives every node the right number, but it can meet a deep node before a higher one. The picture below shows this on the test `preorder-trap`.

<figure data-figure="depth-first"></figure>

Another version takes a node, follows its right children to the end, and queues each left child it passes. It fails the same test in the same way: it reaches 5 and 6 before 7.

### Which child moves

It is easy to swap the two sides. Then a line of right children is spread over many diagonals. The picture below runs that slip on the test `mirror-trap`.

<figure data-figure="swapped"></figure>

### Cost

Each node enters and leaves the queue once, so the walk is O(n). Putting the `d` diagonal numbers in order adds O(d log d). Since `d` can be as large as `n`, the bound is O(n log n) time. The C++ and Java versions use a sorted map, which stays within the same bound.

The sort can go. A left step adds exactly one, so the diagonals run from 0 with no gaps. Buckets in a plain list, read from 0 up, make it O(n).

The queue and the buckets hold each node at most once, so the space is O(n).
