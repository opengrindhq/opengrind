## Pattern

Bottom-up pass over a tree (tree dynamic programming), where each node keeps one cost for every set of colours. The sets are stored as bitmasks.

## Key insight

Edges between the start and the finish are walked once, and every other edge the walk uses is walked twice. A parent only needs to know which colours a branch can bring, and the fewest edges for each set. There are only seven sets.

## Questions that lead there

1. Show `question`. How many balls of each colour should we pick up, and why no more?
2. Which edges does every walk from the start to the finish have to cross?
3. Say we already chose the three nodes to pick at. How long is the walk? Show `every-pick`, then step through it.
4. Two picks lie in the same branch. What happens to the edges they share?
5. How many picks could there be with 20,000 nodes? What do we work out again and again?
6. Hang the tree from the finish. What does a parent need to know about the branch below it?
7. How many different sets of colours can a branch bring?
8. Show `join-up` at its start. Why does every node have one 0 in its row?
9. A side branch joins its parent. What does its edge cost, and may we leave the branch out? Step through to the branch at node 5.
10. The route edge joins last. What does it cost, and may we leave it out? Step to the end.
11. In that last step, why does RGB take blue from one branch and green from the other?

## Traps

- **Counting every edge twice.** Ask: "Does the walk have to come back to where it began?" Let them run `three-line-trap`.
- **Letting the walk skip a route edge.** Ask: "Where does the walk begin, and how does it get to the finish without this edge?" Let them run `example-2`.
- **Going into every side branch.** Ask: "Which colour does this branch bring that we still need?" Let them run `cluster-of-reds`.
- **Always walking to the nearest missing colour.** Ask: "How far is that node from the finish?" Let them run `example-4`.
- **Joining by node number.** Ask whether a parent always has the smaller number once the tree hangs from the finish. Let them run `example-1`.
- **Leaving out the picks.** Ask what the time counts besides walking. Let them run `start-is-finish`.

## Prerequisites

- A tree given as a list of edges, and how to list each node's neighbours.
- Breadth-first order from a chosen root, which reaches every parent before its children.
- Bits as a set: each colour has a bit, and OR joins two sets.
