## Pattern

Repeatedly remove nodes that nothing still waits on. What refuses to go is where the cycle is.

## Key insight

Nodes on a cycle wait on each other forever, so none of them can be removed. A node left over always has a node still waiting on it, and walking back along those waits must eventually repeat, which is a cycle.

## Questions that lead there

1. If a node has nothing pointing into it, can it be part of a cycle?
2. What happens to the nodes it points to once you take it out?
3. When the removing stops, what is left, and what do all those leftover nodes have in common?
4. Does a node that points to itself ever get removed?
5. How do you know the whole graph was checked, not just the part around node 0?

## Traps

- **Reaching a node twice.** Ask: "Two arrows reach node 3. Did you go round in a circle?" Let them run `diamond-with-loner`.
- **Starting from one node.** Ask what happens to nodes that node 0 cannot reach. Let them run `zero-start-trap`.
- **Forgetting the self-arrow.** A node that points to itself is a cycle, and it can never be removed. Let them run `self-loop`.

## Prerequisites

- Graphs as adjacency lists.
- A queue used to visit nodes in order.
- Why a walk along arrows that never ends must repeat a node.
