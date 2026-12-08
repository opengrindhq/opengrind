## Pattern

Remember what you have already seen, and look up the partner each new value needs.

## Key insight

For each value, the partner it needs is fixed: the target minus the value. Asking whether that partner has already been visited answers the question for one node in a single lookup, and the shape of the tree no longer matters.

## Questions that lead there

1. Pick one node. What value would its partner need to have?
2. Searching the whole tree again for every partner: how many steps is that on a tall tree?
3. After you visit a node, what could you keep so you do not have to search for it again?
4. Does the order you visit the nodes change the answer?
5. What must you check before you add a value, so a node is never paired with itself?

## Traps

- **Pairing a value with itself.** Ask: "Is there a second node with this value?" Let them run `single-node-double`.
- **Looking only at children.** Ask: "Where can the partner of a node sit in the tree?" Let them run `grandchild-pair`.

## Prerequisites

- Binary search trees, and the order of their values.
- Sets, and checking membership in one step.
- Walking a tree without recursion, with a stack of nodes still to visit.
