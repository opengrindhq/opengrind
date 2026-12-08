## Pass over every link

Start with the signal at node k at time 0 and every other node at infinity. Go through every link and update its target if that gets the signal there sooner. A route with the fewest links has at most n - 1 links, so n - 1 passes settle every node. Stop early if a pass changes nothing.

This is correct and simple to write. Each pass costs O(m), so the whole run is O(n × m). With at most 100 nodes and 6,000 links, that is about 600,000 steps.

## Settle the nearest node each round

Keep the best known time for every node. Each round, take the unsettled node with the smallest known time and settle it. Its time cannot get any smaller, because every link takes zero or more time. Let it update the nodes its outgoing links reach. After n rounds, every reachable node is settled. The answer is the largest settled time, or -1 if some node has no time.

Choosing the smallest node by scanning all nodes costs O(n) per round, so O(n² + m) overall. A priority queue gives O(m log n), which only matters with far more nodes.

## A walk through example 1

Links: 1 to 2 at 3, 1 to 3 at 1, 3 to 2 at 1, and 2 to 4 at 2. Starting at node 1, node 1 is settled at 0. Node 3 is then the nearest, at 1. Settling it gives node 2 the time 2, which beats the direct 3. Node 2 is settled at 2, and it gives node 4 the time 4. The largest settled time is 4, so the answer is 4.
