## Pattern

Two walkers, each covering the lists in a different order. Each one walks its own list and then the other, so both cover the same number of nodes.

## Key insight

After the join, the two lists are the same nodes. Before it, each list has its own nodes. If each walker covers its own list and then the other, both cover the same total, so they reach the join together. If there is no join, both reach the end together.

## Questions that lead there

1. Which nodes are common to both lists, and where does the common part start?
2. Why does the join sit at different distances from the two heads?
3. If each walker covers its own list and then the other, how many nodes does each one pass before it meets the other?
4. What happens when a walker reaches the end of its list?
5. Could the two walkers ever stand on different nodes after each has passed the same number of nodes?

## Traps

- **Comparing values.** Ask: "Can two separate nodes hold the same number?" Let them run `trap-equal-values`.
- **Walking in step without switching.** Ask what happens when the lists differ in length. Let them run `trap-switch-needed`.
- **Returning a head when nothing is shared.** Ask what to return when no node is shared. Let them run `single-both-separate`.

## Prerequisites

- Following a link from one node to the next.
- Telling whether two references point at the same node.
