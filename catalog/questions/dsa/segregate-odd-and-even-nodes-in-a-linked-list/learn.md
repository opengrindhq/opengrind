## Pattern

Partition a list in one pass: each node joins one of two groups, and the groups are joined at the end.

## Key insight

Each node only needs to be attached to the end of its own group. Attaching keeps every group in its original order, so no sorting is needed. The two groups then join with one link, and the last link of the even group must be cut.

## Questions that lead there

1. What does the answer look like, and which nodes have to move?
2. As you walk the list, what decides which group a node belongs to?
3. If you add each node to the end of its group, what order do the nodes end up in?
4. What do you need to remember about each group to keep adding to it?
5. After the walk, what is still wrong with the last node of each group?

## Traps

- **Testing the group by position.** Ask whether a node's place in the list decides its group. Let them run `two-nodes-even-first`.
- **Building each group at the front.** Ask what order the odd nodes come out in. Let them run `odd-order-trap`.
- **Leaving the even chain open.** Ask what the last even node still points to. Let them run `typical-mixed`.

## Prerequisites

- Linked lists: following `next` pointers and relinking them.
- Keeping a head and a tail for a growing list.
