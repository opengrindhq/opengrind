## Pattern

Walk from a node back up to the root. The list gives downward links only, so you record the upward link for each node while reading the list once.

## Key insight

The list gives every child but not every parent. Reading it once and writing down who lists whom gives the upward link for each node. From x, follow those links to the root, then reverse the list you collected.

## Questions that lead there

1. To print a path that starts at the root, which end of the path do you know first?
2. From x, which node do you need next, and how would you find it from the list?
3. How many entries does one pass over the list read, compared with the number of nodes?
4. What do you do with the values you have collected once you reach the root?
5. What would it cost to scan the whole list again at every step up?

## Traps

- **Keeping dead ends.** Ask whether the path should include a branch that led nowhere. Let them run `dead-end-left-trap`.
- **Forgetting to reverse.** Ask which end of the path the walk up produces first. Let them run `left-chain`.
- **Dropping the root.** Ask where the walk up should stop. Let them run `single-node`.

## Prerequisites

- Reading a level-order array that stores a tree.
- Hash maps that map a key to a value.
- Following links from one node to the next.
