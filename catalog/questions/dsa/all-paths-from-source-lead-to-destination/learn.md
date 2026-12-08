## Pattern

A depth-first search from the source that records, for each node, whether every walk from it is already known to be safe.

## Key insight

A node that has been fully explored and found safe stays safe for every walk that reaches it. A road back to a node on the current walk means a walk that never stops, so the answer is false.

## Questions that lead there

1. Starting at the source, what can a walk do at each node?
2. When does a walk stop? What makes a stop acceptable?
3. If a walk reaches a node it is still standing on, what can it do next?
4. If a node has been checked and found fine, does it need checking again from another walk?
5. What happens to the destination if it has a road out?
6. If the source has no roads out, what is the only walk there is?

## Traps

- **Checking only that the destination is reachable.** Ask: "Is there a walk that stops somewhere else?" Let them run `dead-end`.
- **Treating a node seen before as finished.** Ask: "Can a walk come back to a node it has not yet left?" Let them run `self-loop`.
- **Letting walks run past the destination.** Ask: "Must a walk stop as soon as it reaches the destination?" Let them run `dest-has-exit`.
- **Forgetting the walk with no roads.** Ask: "If the source is the destination, what is the shortest walk?" Let them run `source-is-destination`.

## Prerequisites

- Graphs as lists of roads out of each node.
- Depth-first search with an explicit stack.
- The idea of a cycle in a directed graph.
