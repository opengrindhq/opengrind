# Find Center of Star Graph

In a star, one node touches every edge. The task is to find it. The edges come in no particular order, and either end of an edge can be the center.

## Try each node

For each node, count how many edges touch it. The center is the node touched by all n - 1 edges. Every candidate is checked against every edge, so the time is O(n^2) and the space is O(1). At n = 100,000 that is far too slow, so this approach fails the largest tests.

## Count the edges at each node

Keep a count of how many edges touch each node, in one pass. The center touches n - 1 edges and every leaf touches exactly one, so the largest count is the center. This takes O(n) time and O(n) space.

## Find the end the first two edges share

Any two edges of a star both touch the center, and they can share no other node. So the one node that appears in both of the first two edges is the center. Check the first end of the first edge against both ends of the second edge. If it matches, that is the center. If not, the second end is. This takes O(1) time and O(1) space, and it does not read the rest of the list.

## Walkthrough

Take the edges [4, 1], [4, 3] and [2, 4]. The first two edges are [4, 1] and [4, 3]. The first end, 4, appears in the second edge, so the answer is 4. The counting approach gives the same answer after reading all three edges.
