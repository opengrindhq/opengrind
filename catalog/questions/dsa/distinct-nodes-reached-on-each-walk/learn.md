## Pattern

Every node has one arrow out. Walk until you meet a node you know, score the loop by its length, then score the rest of the walk backwards.

## Key insight

A walk from a node off the loop visits that node, then all that the next node's walk visits. So its score is the next node's score plus one. Loop nodes all score the loop's length.

## Questions that lead there

1. Show `question`. Start at node 0 and follow the arrows. Which nodes do you visit, and when do you stop?
2. Must every walk end up repeating a node? Why?
3. How would you score every start with no cleverness at all? Show `every-start`, then step through it.
4. Which rows of that grid visit the same nodes again? What would a line of 100,000 nodes cost?
5. Two walks meet at a node. Can they part again after that?
6. Walk from node 0 and write the nodes down. Show `walk-once`, then step through it. What does it mean when the arrow leads back to a node on this walk?
7. Every node on that loop gets the same score. What is it, and why?
8. Node 3 points into the loop. What does its walk visit? Show `fill-in`, then step through it.
9. Why do we score the front of the walk from its end back to its start?
10. What happens when a new walk meets a node an earlier walk scored? Show `each-once`, then step through it.

## Traps

- **Scoring every start with the loop's length.** Ask: "Node 0 is not on the loop. Does its walk visit node 0?" Let them run `tail-into-loop`.
- **Treating a node on the current walk as finished.** It has been visited, but it has no score yet. Ask what its score is at that moment. Let them run `two-cycle-minimum`.
- **Scoring the front of the walk from its start.** Ask whether the next node has a score yet. Let them run `chain-into-pair`.
- **Writing the fill as recursion.** Ask how many calls are open on one long line of nodes. Let them run `long-tail`.

## Prerequisites

- Following links from one item to the next, as in a linked list.
- Keeping a set of what has been visited.
- Storing an answer to use it again.
