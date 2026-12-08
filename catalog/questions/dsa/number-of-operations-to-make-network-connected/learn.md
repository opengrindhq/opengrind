## Pattern

Group items that are already linked, then count the groups. The answer comes from the count, not from the links themselves.

## Key insight

A cable can be moved for free only when it joins two computers that are already in one group. Joining the groups together takes one moved cable per join. So the answer is the number of groups minus one, and it is possible only when there are at least n - 1 cables in all.

## Questions that lead there

1. Before any cable is read, how many groups are there?
2. When a cable joins two computers in different groups, what happens to the count?
3. When a cable joins two computers already in one group, what happens to the count? Is that cable useful?
4. How many cables must a network of n computers have before it can be connected at all?
5. How can you keep track of which groups are which while cables arrive in any order?

## Traps

- **Counting every cable as a join.** Ask: "Does a cable that closes a loop lower the group count?" Let them run `two-triangles`.
- **Forgetting the cable count.** Ask: "Could the groups be merged with the cables you have?" Let them run `not-enough-cables`.
- **Recursing down a long line.** Ask: "How deep does your search go on a line of 100,000 computers?" Let them run `large-short-line`.

## Prerequisites

- Graphs as lists of links, and what a connected piece is.
- A simple way to track which group an item belongs to.
