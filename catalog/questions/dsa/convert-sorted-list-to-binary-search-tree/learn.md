## Pattern

Divide and conquer, built in order: split the count in two, build the left part, take the next list value as the root, then build the right part.

## Key insight

Read from left to right, a search tree's values are the list itself. So if the left part is built first, the list is already standing on the root. The counts decide the shape, and no middle has to be found.

## Questions that lead there

1. Show `question`. If you choose one value as the root, which values go on its left and which on its right?
2. Make the first value the root every time. What shape is the tree for ten values?
3. Which root makes the two sides' counts as close as they can be?
4. A linked list can't jump to its middle. How could two walkers at different speeds find it?
5. Show `walk`, then step through it. How much of the list does each row of the grid cross again?
6. How many rows are there for n values, and so what do all the walks cost?
7. Look at the finished tree in `walk`. What do you get if you read its values from left to right?
8. You know a part has six nodes. How many go on its left, and how many on its right? Did you need any value to answer?
9. If the left part is built first and takes its values from the list, which value is the list standing on next?
10. Show `build`, then step through it. Why can't the root of a part with a left side take its value first?
11. If two sides differ by at most one node, how far apart can their heights be?

## Traps

- **First value as root.** Ask how high each side of the root is for three values. Let them run `rising-trap`.
- **Root's value taken before the left part is built.** Ask which value of `[-4, 9]` belongs on the left. Let them run `two-nodes`.
- **A list position for each call.** Ask where the list stands after the left part returns. Let them run `example-1`.
- **As many nodes on the right as on the left.** Ask where the root itself is counted. With an even count the list runs out. Let them run `two-nodes`.
- **Merging equal values.** Ask how many nodes the tree must have. Let them run `all-equal-values`.
- **The fast walker checked against the end of the list, not the end of the part.** Ask where a left part's links lead. Let them run `two-nodes`.

## Prerequisites

- Binary search trees and in-order walks.
- Recursion that splits a problem into halves.
- Linked lists: walking them, and why they have no positions to jump to.
