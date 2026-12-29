## Take the farthest jump, one at a time

One shortest path is easy to find with a breadth-first search. The hard part is the size. When all 100,000 values are close, almost every pair of nodes has an edge. That is about 5 billion edges, too many even to list, and there are 100,000 queries.

The sorted order saves us from listing them. The nodes after node `i` that one edge can reach hold values up to `nums[i] + max_diff`. Those nodes sit side by side, so we only need the last one. Call it `far[i]`.

The picture below finds it for each node. The end of the run never moves left, so one pass over the list is enough.

<figure data-figure="reach"></figure>

**A node further right never reaches less far.** So the farthest jump is always a safe choice. Any shorter jump lands on a node that can do no better afterwards. Going left never helps either, for the same reason.

So start at the smaller node of the pair and keep jumping to `far`, until the larger one is within reach. If a jump goes nowhere, there is a gap, and the answer is -1. The picture below answers four queries this way. Watch the second and third: both walk from node 0 to node 2, and nothing is remembered.

<figure data-figure="walk"></figure>

This is correct, but one walk can take almost `n` jumps. The time is O(n) to set up and O(n) for each query. In the test `long-chain`, every jump moves by one node, and the queries need over 3 billion jumps in total. The space is O(n).

## Greedy farthest jumps with power-of-two tables

The jumps never change from query to query. So we can work out some longer ones before the first query arrives.

### Prepare longer jumps

Suppose we know where 1 jump lands from every node. Then 2 jumps are that move made twice. And 4 jumps are the move of 2 made twice. Each row of the table below comes from the row above it.

<figure data-figure="longer-jumps"></figure>

We keep rows for 1, 2, 4, 8 and so on. Any number of jumps is a sum of different sizes from that list, such as 3 = 2 + 1.

### Answer a query

We don't know how many jumps the answer has. So we look for **the most jumps that still stop before `v`**. One more jump then reaches it.

Try the sizes from largest to smallest. If a move stops before `v`, make it. If it lands on `v` or past it, don't, and try the next size.

Two kinds of query need no jumps. If `u` equals `v`, the answer is 0. If a gap lies between them, the answer is -1. To spot a gap, we number the groups of connected nodes once, from left to right.

<figure data-figure="stop-short"></figure>

This method is called binary lifting. Here it lifts a node along its farthest jumps.

### Why it's correct

More jumps never land further left. So when a move of 4 is refused, every larger count is refused too, and fewer than 4 jumps are left to find. The smaller sizes can add up to any count below 4. So when the last size has been tried, we hold the largest count that stops before `v`.

A move that lands exactly on `v` must be refused as well. In the picture, 4 jumps from node 0 land on node 5. A node at a gap stays where it is, so 8 jumps would land there too. Landing on `v` doesn't say how many of those jumps were needed. On `example-1`, accepting such a move answers 8 for the first query, and the right answer is 5.

### Cost

For 100,000 nodes, 17 rows are enough. That is O(n log n) time to set up and O(n log n) space, about 1.7 million entries. Each query tries every size once, so it takes O(log n) time. With `q` queries, the total time is O((n + q) log n).
