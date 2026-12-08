## Pattern

Split the nodes into groups by value, by changing links, then join the groups in order.

## Key insight

The values are only 0, 1 or 2, so each node goes to one of three chains, and each chain only needs a head and a tail. Appending to a tail costs one step, and joining three chains costs three more. Nothing needs to move twice.

## Questions that lead there

1. Write the version that inserts each node into a sorted chain. What is the worst input for it?
2. Why is it enough to know only the first and last node of each chain?
3. What must happen to a node's old next link before you reuse the node?
4. If a chain is empty, what does joining it do to the link before it?
5. Why does the statement forbid making new nodes, and what does that rule rule out?

## Traps

- **Dropping the ones.** Ask where the 1s go in the final list. Let them run `ones-then-zero`.
- **All ones at the end.** Ask what happens to a list that ends with ones before the zero. Let them run `zeros-at-end`.

## Prerequisites

- Singly linked lists and changing next links.
- Keeping a head and a tail for a chain you are building.
- Why a loop can appear when a stale link is left behind.
