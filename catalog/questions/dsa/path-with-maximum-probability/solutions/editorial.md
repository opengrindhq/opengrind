## Relax every link until nothing improves

Start with a best chance of 1 at the start node and 0 everywhere else. Go through every link, and whenever a link gives its far node a better chance than it has, update that node. Keep going until a full pass changes nothing. Then the end node's chance is the answer.

This is correct, because a chance only ever rises and the chances are bounded. But one pass can only extend a route by the links it happens to visit in order. On a long line of nodes, that can take a pass per link. The time is O(V × E) in the worst case, and the space is O(V).

## Settle the most promising node first

Chances only fall as a route grows, since every probability is at most 1. So the node with the highest chance found so far is already as good as it will ever be. Take it off a max-heap, and it is settled. Push its neighbours with their chances multiplied by the link probabilities, and repeat. When the end node comes off the heap, return its chance.

Walk through the first example, with the direct link from 0 to 4 at 0.3 and the path 0, 1, 2, 3, 4 at 0.8 per link and then 0.9. The heap starts with the start node at 1. Popping it pushes node 4 at 0.3 and node 1 at 0.8. The 0.8 comes off next and pushes node 2 at 0.64. Then node 2 pushes node 3 at 0.512, and node 3 pushes node 4 at 0.4608, which beats 0.3. The 0.4608 comes off before the 0.3, so 0.4608 is the answer.

The time is O((V + E) log V) with a heap, and the space is O(V + E). Stale heap entries are skipped when they come off.
