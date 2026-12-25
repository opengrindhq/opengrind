## Count the listed nodes from the bottom up

With two listed nodes, the answer is where their paths to the root meet. Here the list can hold any number of nodes, and one more can push the answer higher.

The plain way is to try every node as the answer. Search beneath it, count the listed nodes found there, and keep the lowest node that finds them all. That is correct, but each search reads the same nodes again. On one long chain the searches add up to O(n²) steps, about 50 million for 10,000 nodes.

There is no need to search again. A node's count is made of three parts: 1 if the node itself is listed, its left child's count and its right child's count. **If the children are counted first, each node needs one short sum.** The lowest node whose count is full, equal to the number of listed nodes, is the answer.

### Children before parents

Put all the nodes in a line, the root first. Then go along the line from the front, and add each node's children at the back. This is breadth-first order. The picture below builds it for the second example. Watch where each blue child lands: always after its orange parent.

<figure data-figure="line-up"></figure>

Read from the back, the same line gives every child before its parent.

### Count from the back

Now walk the line backwards and work out each count. The picture below does this with 11, 17 and 13 listed. Watch for the first count that reaches 3.

<figure data-figure="count-up"></figure>

The answer is 13, a listed node. It counts itself, so its own 1 completes the sum. The root reaches 3 as well, but later, so we keep 13.

### Why the first full count is the lowest

A node with a full count has every listed node beneath it. So does every node above it. Two nodes on different branches can't both be full, because no listed node is beneath both. So the full nodes form one path, from the root down to the answer.

Going backwards, we meet the lowest node of that path first, because children come before parents.

The next picture runs `three-spread`, where 4, 5 and 6 are listed. A solution for two nodes would take 4 and 5 and return 2. Watch the count of 2 stop one short.

<figure data-figure="third-elsewhere"></figure>

Two more mistakes are common. If a node leaves itself out of its count, `self-trap` returns 1 instead of 2. If you walk from the front and stop at the first full count, you always return the root.

### Cost

Each of the n nodes joins the line once and is counted once. Checking whether a node is listed takes constant time on average with a hash set. That is O(n) time. The line, the counts and the set hold at most n items each, so the space is O(n).

You can also count with recursion, where each call returns its node's count. It takes O(n) time too. But the calls nest as deep as the tree, so a chain of 10,000 nodes can run out of call stack. The line has no such limit.
