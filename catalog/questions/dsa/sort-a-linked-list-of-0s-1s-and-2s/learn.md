## Pattern

Three-way partition of a linked list: split the nodes into one chain for each value, then join the chains in order.

## Key insight

There are only three values, so there are only three places a node can go: the end of the 0s, of the 1s or of the 2s. Remember the tail of each and no walk is needed. Each chain holds equal values, so linking the chains in order gives a sorted list.

## Questions that lead there

1. Show `question`. What may you change, and what must stay as it is?
2. How would you sort the nodes with no cleverness at all? Show `insertion`, then step through it.
3. Which nodes are grey in the chain, and why? What list makes that walk longest every time?
4. Every walk ends just after a group of equal values. How many such places are there?
5. So what would you remember, to get there without walking? Show `collect` at its start, then step through it.
6. In the step that moves a node, what must you save before you change its link?
7. All the nodes are in chains. How many links are still missing? Show `join`, then step through it.
8. What if the list has no 1s? Ask for a guess, then show `skip` and step through it.
9. What does the last node of the answer link to, and who made sure of that?

## Traps

- **Dropping the ones.** Ask where the 1s go in the final list. Let them run `ones-then-zero`.
- **Leaving an old link on the last node.** Let them run `example-1` without clearing any links. Ask what the 2 still points at, and what points at the 2.
- **Joining through an empty chain.** Ask what the tail of an empty chain is. Let them run `example-2`, which has no 1s, and `no-zeros`, where the answer's head is not a 0.
- **An empty list.** All three chains are empty. Let them run `empty-list`.

## Prerequisites

- Walking and relinking a singly linked list.
- Keeping a head and a tail for a chain you are building.
- Knowing that a node can be reached only through a link or a variable that points at it.
