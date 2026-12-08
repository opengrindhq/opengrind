## Pattern

Put a fixed starting node in front of the list, so that every real node has a node before it, and remove by relinking the node before.

## Key insight

Removing a node means pointing the node before it at the node after. The head has no node before it, so a placeholder node in front makes the head a normal case. A pointer that only advances when it keeps a node never skips a match that follows a removal.

## Questions that lead there

1. What must you change to remove a node from a list?
2. Which node do you need to stand on to remove the one after it?
3. What goes wrong if the head is the node to remove?
4. After you remove a node, which node should the pointer look at next?
5. What do you return if the head was removed?

## Traps

- **Forgetting the head.** Ask what happens when the very first node matches. Let them run `head-match`.
- **Missing a run of matches.** Ask whether the next node could also match right after a removal. Let them run `run-of-matches`.
- **Recursing down a long list.** Ask how deep the calls go on 10,000 nodes. Let them run `deep-list`.

## Prerequisites

- Linked lists: nodes with a value and a next pointer.
- Pointers and relinking one node to another.
