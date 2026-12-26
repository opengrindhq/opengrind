## Pattern

Two climbs in a tree, from two nodes toward the root, that join at one node and share everything above it.

## Key insight

Every node has one parent, so it has exactly one climb to the root. The path goes up from the first node to the meeting node, the first node both climbs share, then down to the second. From the same depth, both climbs reach the meeting node on the same step.

## Questions that lead there

1. Show `question`. Which way can you move from a node, if all you have is its parent? How many climbs to the root does a node have?
2. Write out the climb from node 3 and the climb from node 5. Where do they join? Which part of each climb is on the path?
3. How could the climb from `n2` know that it has reached a node of `n1`'s climb? Show `list-climb`, which uses nodes 3 and 4, then step through it.
4. The root was kept too. Why is it not on this path? What if we always joined the climbs at the root? Show `through-root`, then step through it.
5. How much work is it to look for a node in the list, once for every step of `n2`'s climb? What if both climbs are very long?
6. Could we drop the search, and only compare the two nodes we stand on? What if one node is deeper than the other?
7. How would you find which node is deeper, and by how much? Show `deeper-first`, then step through it. Why can't lifting go past the meeting node?
8. Now both nodes are at the same depth and still differ. What next? Show `both-up`, then step through it.
9. Why do the nodes from `n2`'s climb go in from the right? What does that mean for the code?

## Traps

- **Going through the root.** Ask: "Does the path have to pass through the root?" Let them run `cousins-trap`.
- **Lifting only once.** The code lifts the deeper node a single time and moves on. Ask: "Do the depths match now?" Let them run `chain-down`.
- **Dropping the first node.** The code starts the path one step too late, at the parent of the first node, and leaves that node out. Ask: "Is the first node itself on the path?" Let them run `two-nodes`.
- **Forgetting to reverse.** The nodes from the second climb are joined in the order they were passed. Ask: "Which node must come last?" Let them run `small-balanced`.
- **Equal nodes.** Ask: "How many nodes are on the path from a node to itself?" Let them run `same-node-trap`.

## Prerequisites

- A tree stored as a list of parents, and climbing it with a loop.
- Adding to the end of a list, and reversing it.
