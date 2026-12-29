## Add up the incoming labels for each node

Each value in `edges` says where a node's arrow goes. A score needs the opposite: which arrows come in. The list doesn't say that directly, so we have to search for it.

The simplest way is to score one node at a time. Go through all the arrows, and add the label of each node that points at this one. Keep the node with the highest total.

The picture below does this on the last example. The grid has a row for each node and a column for each arrow. Each step reads one whole row. The green cells are the arrows that end at that node, so the labels they start from make its score.

<figure data-figure="node-by-node"></figure>

This is correct, because every row is read in full. But look down any column when the run ends. Each arrow was read six times, and it counted only once.

With 100,000 nodes, that is 10 billion reads. The time is O(n²), which is too slow. It needs only O(1) extra space.

## One total per node, filled in one pass

An arrow ends at exactly one node, so its label belongs to exactly one score. And the list already says which: node `i` adds `i` to the score of node `edges[i]`.

So keep a score for every node, all starting at `0`. Read each arrow once and add its label where the arrow ends. The picture below fills the same grid, but by columns. Watch how each step goes straight to one cell and leaves the rest of the column alone.

<figure data-figure="arrow-by-arrow"></figure>

Six reads did the work of thirty-six. The scores are the same, because the same labels were added in a different order.

Now go through the scores from node `0` up, and keep the best node so far.

<figure data-figure="pick-highest"></figure>

### Why ties come out right

We look at the nodes from the smallest label up. The best node moves only when a score is strictly higher. So among nodes with the same score, the first one seen stays, and that is the smallest label.

Writing `>=` instead of `>` breaks this. In `tie-trap`, `edges = [1, 0, 4, 4, 0]`, and nodes 0 and 4 both score 5. The picture below shows the best moving to node 4 at the end, when the answer is 0.

<figure data-figure="later-tie"></figure>

### How big a score can get

A score adds up labels; it doesn't count arrows. If 99,999 nodes all point at one node, its score is close to 5 billion. A 32-bit integer stops near 2.1 billion. So C++ needs `long long` and Java needs `long` for the scores. Python's integers grow as needed, and JavaScript's numbers are exact far beyond this.

### Cost

One pass reads the arrows and one pass reads the scores. That is O(n) time. The scores take one number for each node, so the space is O(n).
