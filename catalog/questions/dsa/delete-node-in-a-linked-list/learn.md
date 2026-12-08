## Pattern

Change the given node to look like its successor, then route around the successor.

## Key insight

You cannot reach the node before the given one, so you cannot unlink the given node the usual way. Overwriting its value with the next value, and linking past the next node, gives the same list in constant time.

## Questions that lead there

1. What do you have, and what can you not reach?
2. To remove a node in the usual way, you change the link of the node before it. Which link can you change instead?
3. After you copy a value, which node now holds the value that was in the next node?
4. Why does the guarantee that the node is not last matter?
5. How would the deletion look if you could reach the head?
6. What does the list look like to the caller after both changes?

## Traps

- **Unlinking before copying.** Ask: "Which node's value are you reading after you change the link?" Let them run `middle-node`.
- **Special-casing the last node.** Ask: "Which values are left in the list when you drop the last node?" Let them run `second-to-last-trap`.

## Prerequisites

- Singly linked lists and next links.
- The difference between a node's value and the link that follows it.
