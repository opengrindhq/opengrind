## Pattern

A property that depends on what comes next, worked out from the end of the chain back to the start.

## Key insight

A node is safe exactly when all of its arrows lead to safe nodes. Start with the dead ends, which are safe, and let safety spread backwards along the arrows. A loop never settles, so nodes in it stay unsafe.

## Questions that lead there

1. Which nodes can you be sure of without looking at anything else?
2. When can you be sure of a node that points somewhere else?
3. Once a node is known to be safe, which nodes need to hear about it?
4. How do you know when a node has heard from all of its targets?
5. What happens to a loop in this process, and why?
6. Does a node that points at itself ever settle?

## Traps

- **Looking one step ahead.** Ask what happens to a chain longer than one arrow. Let them run `one-hop-trap`.
- **Seeing a node twice.** Ask whether two routes that meet at one node make a loop. Let them run `diamond-trap`.
- **Self-loops.** Ask what a node that points at itself can ever settle to. Let them run `self-loop-then-sink`.

## Prerequisites

- Adjacency lists, and building the same graph with the arrows reversed.
- A queue, and counting down a value until it reaches zero.
- Depth-first search, for seeing loops.
