## Flip each queried subtree

One query is short to write down, but it can change almost every node in the tree. A query on node 1 changes all of them.

The simplest way is to do what the queries say. For each query, visit the named node and every node below it, and flip each one. A node together with everything below it is called its subtree. At the end, count the ones.

The picture below runs the fourth example, one query at a time. The tree shows the values now. The grid keeps a row for each query, with orange boxes for the nodes it flipped.

<figure data-figure="every-flip"></figure>

This is correct, because it does exactly what was asked. But five queries on six nodes already cost fourteen flips. With `n` nodes and `q` queries it can take O(n × q) time. For 100,000 of each, all on node 1, that is 10 billion flips. The values take O(n) space.

## Carry parity down the tree

The last grid says more than the answer. Look down one column and count its orange boxes. An odd number leaves the node at 1, and an even number brings it back to 0. So we never need the order of the flips, or their exact number. We need only whether the number is odd or even, which is called its **parity**.

### One flip per query

First, note each query on the node it names, and go no further. `flip[v]` starts at 0, and every query on `v` turns it over. It ends at 1 when `v` was queried an odd number of times.

Watch node 3 in the picture below. Its second query turns the flip back.

<figure data-figure="own-flips"></figure>

### From the parent to the child

**A query that flips a node's parent always flips the node too.** The only other queries that reach the node are those on the node itself. So a node's value is its parent's value, turned over once more if its own flip is 1.

This is XOR, written `^` in code: 0 when two bits are the same, and 1 when they differ. So `value[v] = value[parent] ^ flip[v]`.

The parent of node `v` is `v // 2`, the half of `v` rounded down. It has a smaller number than `v`. So going from 1 to `n` finishes every parent before its children. Node 1 has no parent. It reads `value[0]`, a spare slot that stays 0.

In the picture below, read each column of the grid from top to bottom. Its first two boxes make the third.

<figure data-figure="pass-down"></figure>

### Why it's correct

Node 1 is reached only by queries on itself, so its value is its own flip. Every other node starts from a finished parent, which already includes every query from above. Its own flip adds the rest, so no query is missed or used twice.

Two near misses are worth knowing. Keeping the queried nodes in a set forgets repeats: with `n = 6` and queries `[3, 3]` it answers 2, and the answer is 0. Using the parent's flip in place of its value looks only one level up. With `n = 9` and the single query 1, it answers 3 and not 9.

### Cost

Each query changes one flip, and each node is worked out once. That is O(n + q) time. The two lists, `flip` and `value`, take O(n) space.
