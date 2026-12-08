## Pattern

Split one list into two in a single pass, then join them back together.

## Key insight

Each node can be decided by its own value, so the two groups can be built as the list is walked. Adding to each group's tail keeps the original order inside it, and two links join the groups at the end.

## Questions that lead there

1. If you could look at one node at a time, what would you need to know to decide where it goes?
2. While you walk, how many chains do you need to keep track of, and what must each one remember?
3. When a node joins a group, what has to change so that it lands at the end of that group?
4. After both groups are built, which links connect them into one list?
5. What can still point at a node in the wrong place once the groups are joined?

## Traps

- **Treating a node equal to x as small.** Ask which group a value of exactly x belongs to. Let them run `equal-to-x-trap`.
- **Reversing a group by adding each node to its front.** Ask what happens to the nodes already in the group. Let them run `order-trap`.
- **Leaving the end of the large chain open.** Ask what the last node in the large chain points at. Let them run `two-nodes-swap`.

## Prerequisites

- Walking a singly linked list and changing its next pointers.
- Keeping a tail pointer so a node can be added at the end in constant time.
