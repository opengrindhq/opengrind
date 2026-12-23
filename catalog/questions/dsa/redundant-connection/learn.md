## Pattern

A graph's edges read in order, and the question is which edge first joins two nodes that are already linked. Groups of linked nodes, each named by a root, answer it: union-find.

## Key insight

A loop can't close until its last edge arrives. So the first edge whose two ends are already linked is the loop's last edge in the list, the one to return.

## Questions that lead there

1. Show `question`. Which edges could go and leave every node linked? What do they have in common?
2. How would you test one edge with no cleverness? Which edge would you test first, and why? Show `take-out`, then step through it.
3. In `take-out`, why did two edges have to stay?
4. How much work is each test, and how many tests could there be?
5. Now read the edges from the top of the list. When does a new edge close a loop?
6. When that happens, which edges of the loop have been read already? So where in the list is the closing edge?
7. How could you tell, fast, that two nodes are already linked? What is a root, and how do you find one?
8. Show `join`, then step through it. What does each edge change in the table of parents?
9. In `join`, when edge 2–3 arrives, both nodes have been seen before. Why does it close no loop?
10. On the last step of `join`, why do matching roots mean a loop?
11. Why did the run never need to read the last two edges?

## Traps

- **Returning the last edge in the list.** Ask: "Is the last edge always on the loop?" Let them run `last-edge-trap`.
- **Checking only that both ends were seen before.** Ask whether the two ends must be linked, or only seen. Let them run `seen-trap`.
- **Checking only for a direct edge between the ends.** Ask whether two nodes must be neighbours to be linked. Let them run `pentagon`.
- **Testing edges from the top of the list.** Taking edges out one by one finds the loop's first edge that way. Let them run `triangle`.
- **Joining the two ends, not their roots.** Setting the parent of one end to the other cuts that end away from its old group. Ask what happens to the rest of that group. Let them run `chord-early`.

## Prerequisites

- Graphs as lists of edges, and what a loop is.
- Walking a graph with a search.
- Following a chain of links to its end.
