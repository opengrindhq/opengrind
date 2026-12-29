## Look up each position from the head

In an array you can read any item directly. A linked list gives you only its first node, the head. Every other node is known only to the node before it, through a link.

The simplest plan treats the list like an array anyway. Count the nodes, then look up position 0, position 1, and so on, and compare each value with `k`. To reach position `p`, start at the head and follow `p` links.

The picture below looks for 7 this way. Watch the grid: each lookup fills one row, from the first column to the node it compares.

<figure data-figure="by-position"></figure>

It is correct, because every position is compared until one matches. But the rows keep getting longer. On a list of 100,000 nodes without `k`, the lookups follow 0 + 1 + 2 + … + 99,999 links, about 5 billion.

That is O(n²) time, which is too slow. The space is O(1).

## Single pass

After comparing a node, we are still standing on it, and it holds the link to the next node. So there is no reason to go back to the head.

Keep one variable, `node`, that starts at the head. Compare its value with `k`. On a match, return 1. Otherwise move `node` along its link and repeat.

The picture below runs this on the same list. The grid is the same too. Each step now fills one cell, and the crosses are the visits we no longer make.

<figure data-figure="walk"></figure>

This walk from the first node to the last is called a linear traversal, or a single pass.

### When each answer is safe

The two answers need different proof. One matching node settles a 1, so the code returns at once. A node that doesn't match rules out only itself, so a 0 has to wait for the end of the list.

The picture below looks for 3, which isn't there. Watch for the moment every node is crossed out.

<figure data-figure="walk-miss"></figure>

So `return 0` belongs after the loop. Put it inside, and the first example fails: the head holds 4, and the code gives up before it reaches 7.

### The trap at the last node

The loop must run while `node` exists. A common slip is to run it while `node.next` exists. The picture below shows what that costs on the fourth example, where only the last node holds `k`.

<figure data-figure="stops-early"></figure>

With a single node, that loop never runs at all. On the list 5 with `k = 5`, it returns 0.

### Cost

Each node is compared at most once, and each comparison takes constant work. That is O(n) time. In the worst case nothing faster exists: the values are in no order, so a node left unchecked could be the one holding `k`.

Only `node` is stored, so the space is O(1).
