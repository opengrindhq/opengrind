## Pattern

Work one depth at a time. Walk a linked depth through its `next` pointers, and link the children you meet into the depth below.

## Key insight

A linked depth is already a list of its nodes in order, so walking it meets the children below from left to right. Link the last child found to each new one, and missing children need no special case.

## Questions that lead there

1. Show `question`. Which nodes need a link, and which keep `null`?
2. What is the simplest way to see one whole depth in order? Show `level-lists`, then step through it.
3. What happens to a missing child in that list? How long can the list get?
4. Once a depth is linked, how could you visit its nodes in order without the list?
5. As you visit them, in what order do you meet their children?
6. You have just met a child. Which one node must link to it, and what do you have to remember to set that link?
7. Where does the next depth start? Is it always under the leftmost parent?
8. Which depth is linked before you start? Show `walk-children`, then step through it.
9. At node 6 in that picture there are no children. What stays the same, and which link does that make possible at node 11?
10. How does the walk know that it has reached the last depth?

## Traps

- **Linking only the children of the same parent.** Ask what 6 should link to in `cousins`. Let them run it.
- **Looking only at the next parent for a neighbour.** Ask what happens when that parent has no children. Let them run `example-3`.
- **Starting the next depth under the leftmost parent only.** Ask what happens when that parent has no children. Let them run `example-3`, where 5 should link to 10.
- **Assuming both children exist.** Ask what the code does when a node has no left child. Let them run `gap-children`.
- **Not clearing the last child found before each new depth.** Ask what the last node of a depth would then link to. Let them run `example-2`.

## Prerequisites

- Breadth-first search of a tree, one depth at a time.
- Following `next` through a linked list.
