## Rings from every node

Look at one piece of the graph at a time. Pick a starting node and give it the group 1. Its neighbours must be in group 2, their neighbours in group 3, and so on. In other words, the groups are the rings of a search that starts at that node.

Two facts make this work:

- An edge between two nodes in the same ring closes a loop of odd length. Around an odd loop the group numbers would have to alternate odd and even, which an odd count of steps cannot do. So if a search finds such an edge, the answer is `-1`.
- If no such edge exists, the rings are a valid split. In any valid split of a piece, take a node from group 1 as the start: a node at distance d from it sits in a group no higher than d + 1, so the piece cannot use more groups than the rings from that start. Different starts give different ring counts, so the best count for a piece comes from the start that reaches the farthest.

So for each node, run a ring search, return `-1` on an edge inside a ring, and record the number of rings. For each piece, keep the largest count seen. Pieces do not touch, so their group numbers can be placed side by side. The answer is the sum over pieces.

Walk through the second example, `n = 5` with edges `[1,3]`, `[2,3]`, `[4,5]`. Starting from node 1 gives rings `{1}`, `{3}`, `{2}`, so three groups. Starting from node 3 gives two rings, and from node 2 it gives three. So the first piece gives 3. The second piece is a pair, with 2 groups. The total is 3 + 2 = 5.

There are n searches, and each one visits every node and edge once: O(n * (n + m)) time, with O(n + m) space for the graph and one search at a time. With n at most 500 and m at most 10,000, that is around ten million steps.
