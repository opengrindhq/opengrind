## Pattern

Relinking nodes while walking a list, two at a time.

## Key insight

Only links change, so each pair can be swapped with three pointer updates. What has to be remembered is the node in front of the pair, because its link must end up pointing at the swapped pair.

## Questions that lead there

1. Swap only the first two nodes of 1, 2, 3. Which links change?
2. After that swap, which node should the list start from?
3. Once one pair is done, what does the next pair need to hang from?
4. What should happen to a node that has no partner?
5. Does this need extra storage for the nodes, or only a few pointers?

## Traps

- **Losing the node in front.** Ask: "After the swap, which node of the pair is last?" Let them run `long-run-trap`.
- **Dropping the leftover node.** Ask: "Where does a node with no partner go?" Let them run `odd-leftover-trap`.
- **The single node.** Ask what should come back for a list of one node. Let them run `single-node`.

## Prerequisites

- Walking a linked list node by node.
- Changing next pointers without losing the rest of the list.
