## Search from every node

Any two nodes are joined by one path, and the answer is the longest of them. So the simplest method is a breadth-first search from every node, keeping the farthest distance each search reaches. It is correct, since the longest path starts somewhere and the search from that node finds it.

But one search reads the whole tree, so `n` searches cost `n` times that: O(n²) time, O(n) space. At `n = 10,000` that is about 10^8 steps, which is too slow for the limit.

## Two searches

Search from node 0 and keep the farthest node reached. Call it `a`. Then search again, from `a`, and keep the largest distance. That distance is the diameter.

The first search is needed because node 0 may sit in the middle of the longest path. The farthest node from any node is always an end of some longest path, so `a` is a good place to start the second search.

On the first example, `edges` joins 0-1, 0-2, 2-3, 2-4 and 4-5. From node 0 the distances are 1 for node 1, 1 for node 2, 2 for nodes 3 and 4, and 3 for node 5. The first search ends at `a = 5`. From node 5 the distances are 1 for node 4, 2 for node 2, 3 for nodes 0 and 3, and 4 for node 1. The second search reaches node 1 at distance 4, so the answer is 4.

Each search visits every node and edge once: O(n) time, and O(n) space for the adjacency lists and distances.
