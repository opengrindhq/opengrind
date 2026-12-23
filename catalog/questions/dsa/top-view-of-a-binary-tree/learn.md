## Pattern

Give every node a column, then walk the tree level by level and keep the first node met in each column.

## Key insight

A level-order walk meets higher nodes before lower ones, and left before right on the same level. That is exactly the order the rule uses to pick a winner. So the first node met in a column is the one seen, and it never has to be compared with a later one.

## Questions that lead there

1. Show `question`, the tree first. Start at the root in column 0. Which column is 10 in? Which is 60 in?
2. Then show the table. Which nodes share column 1, and which of them do you see from above?
3. Why is 30 seen, although it is the lowest node in the tree?
4. Suppose you list every node, one level at a time, left to right. In that list, where is the winner of a column? Show `scan`, then step through it.
5. Count the grey entries. For a straight chain of 10,000 nodes, how much reading is that?
6. When you first meet a node, how could you tell at once whether it is seen?
7. Show `first-seen`, then step through it. Why is 60 crossed out? Why must its child still join the queue?
8. What if the walk went down the whole left side first? Show `left-side-first`, then step through it. Which node takes column 1, and which one should have it?
9. How do you get from the map to a list that runs from the leftmost column to the rightmost?

## Traps

- **Walking depth first.** Ask: "Can a low node reach a column before a higher one?" Let them run `shadow-trap`, where it gives 5 in place of 6.
- **Writing to the map at every visit.** Ask: "Which node of a column is left at the end?" Let them run `overwrite-trap`, where it gives 1 in place of 5.
- **Stopping at a hidden node.** Ask: "Can a node below a hidden one be seen?" Let them run `example-4`, where 30 would be lost.
- **Returning the map in the order it was filled.** Ask: "Which column is met first?" Let them run `left-chain`, where the values come out backwards.

## Prerequisites

- Binary trees: a node, its left and right children, and how far it is below the root.
- A queue: the first item in is the first out.
- A map from an integer, which may be negative, to a value.
