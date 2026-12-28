## Pattern

Reading a tree in-order to get its sorted order, then counting the cycles of a permutation to get the fewest swaps.

## Key insight

The shape is fixed, so each value has exactly one slot where it can end. Arrows from each slot to that slot form closed loops, and a loop of `k` slots takes `k - 1` swaps. The answer is the number of slots minus the number of loops.

## Questions that lead there

1. Show `question`. What can change in this tree, and what can't?
2. If this were a search tree, which slot would hold the smallest value? Which slot would hold the next one?
3. In what order do you read the slots so that the values only rise? Show `reading-order`, then step through it.
4. The row of values goes up and down here. What should it hold instead?
5. So how many slots can the value 30 end in? Show `where-each-belongs`, then step through it.
6. Start at slot 0 and keep asking where the value belongs. What happens in the end?
7. How many swaps put those four values right? Show `one-loop` one swap at a time. Why does the last swap send two values home?
8. How many swaps does a value that is already home need?
9. Now count them all. Show `count-loops`, then step through it. How do you get the answer from the slots and the loops?
10. Could a cleverer plan use fewer swaps? What can one swap do to the number of loops?

## Traps

- **Sorting the array itself.** Ask: "Where does the smallest value of a search tree sit? Is that index 0?" Show the array-order picture, then let them run `reversed-three`.
- **Reading a node before its left side.** The root then gets the smallest value. Let them run `already-bst`, which needs no swaps.
- **Checking each node only against its own children.** Every parent and child can look right while a value deep on the left is larger than the root. Let them run `balanced-seven`.
- **Returning the number of loops.** Ask what a tree that is already right should return. Let them run `already-bst`.
- **Halving the number of values out of place.** That assumes every swap sends two values home. Let them run `example-4`.

## Prerequisites

- What makes a tree a binary search tree.
- A complete binary tree stored in an array, with children at `2 * i + 1` and `2 * i + 2`.
- Walking a tree with a stack or with recursion.
