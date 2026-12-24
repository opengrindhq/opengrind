## Pattern

A walk over a tree that finishes one whole row before it starts the next, with one answer for each row.

## Key insight

Every node below the root is a child of a node one row up. So reading one row gives two things at once: its largest value, and the whole next row.

## Questions that lead there

1. Show `question`, the tree first. Which nodes are in row 1? Does anything in the tree link 1 to 6?
2. With no cleverness at all, how could you find the largest value in row 2 alone? What would you do for every other row?
3. Show `rescan`, then step through it. How many nodes does each walk look at, and how many values does it give?
4. Suppose you hold every node of row 1. Where are the nodes of row 2?
5. So while you read a row, what two things should you do with each node?
6. Show `row-by-row`, then step through it. When node 5 has been read, what is in `next_row`? How do you know no node of the next row is missing?
7. A new row starts with node 2, and the row above had 9. What should `best` be now?
8. What if every value in a row is negative? If they start `best` at 0, show `zero-start` and step through it.
9. How many times is each node read? Which shape of tree makes a row longest?

## Traps

- **Taking the last node of the row.** Ask whether the rightmost node is always the largest. Let them run `last-not-max`, where row 1 holds 9 and 2.
- **Starting the best at zero.** Ask: "What if every value in the row is negative?" Let them run `negatives-only`.
- **Carrying the best into the next row.** Ask: "What does the row above have to do with this one?" Let them run `example-2`, where the root is larger than everything below it.
- **Starting from a root that isn't there.** An empty tree has no rows. Let them run `empty-tree`.
- **Walking the whole tree for every row.** Ask how many rows a chain has. Let them run `deep-chain`, with 10,000 nodes and one in each row.

## Prerequisites

- Binary trees: a node, its left and right children, and the row it is in.
- A list you read in order while you build another one.
- Keeping the largest value seen so far in one pass.
