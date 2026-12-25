## Pattern

Depth-first search with three marks for each node: unseen, on the walk, or finished. Finished means every walk from the node stops at the destination.

## Key insight

What comes after a node doesn't depend on how we got there, so each node needs finishing only once. A road back to a node still on the walk means a walk that never stops.

## Questions that lead there

1. Show `question`. Name two walks from the source. Where does each one stop?
2. What are the two ways a walk can go wrong?
3. Would it be enough to search until you reach the destination? Show `only-reachable`, then step through it.
4. What if the destination itself has a road out? Show `goes-on`, then step through it.
5. How would you check every walk with no cleverness at all? What happens to the number of walks when routes keep splitting and joining?
6. Two walks reach the same node. Can what comes after it be different for the two?
7. So what could you write down about a node once all its roads are checked? Show `finish`, then step through it.
8. At road 2 → 4, why don't we search node 4 again?
9. When a road leads to a node with no road out, what do you compare? Show `wrong-stop`, then step through it.
10. A road leads to a node that is on the walk, not finished. What can the walk do from there? Show `comes-back`, then step through it.
11. If the source has no road out, what is its only walk, and where does it stop?

## Traps

- **Checking only that the destination can be reached.** Ask: "Is there a walk that stops somewhere else?" Let them run `dead-end`.
- **Taking a node seen before as finished.** Ask: "Has every road out of that node been checked yet?" Let them run `self-loop`.
- **Letting a walk stop at a destination that has a road out.** Ask: "Can a walk stop there, if a road leaves it?" Let them run `dest-has-exit`.
- **Forgetting the walk with no roads.** Ask: "If the source is the destination and no road leaves it, where does the walk stop?" Let them run `source-is-destination`.
- **A function that calls itself on a long line.** Ask how deep the calls go on 10,000 nodes in a line. Let them run `chain-large`.

## Prerequisites

- A graph kept as a list of the roads out of each node.
- Depth-first search: follow one route as deep as it goes, then step back and try the next road.
- A stack, a list where the last item added is the first one taken off.
