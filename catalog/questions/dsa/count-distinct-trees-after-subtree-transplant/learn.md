## Pattern

Number every subtree from the bottom up, so that equal shapes get equal numbers. Then count the different root numbers with a set.

## Key insight

Two nodes have the same shape when their children can be paired up with equal shapes. If equal shapes already share a number, that means their sorted lists of child numbers are equal. So one lookup settles a node, and nothing below it is compared again.

## Questions that lead there

1. Show `question`. Which picks are there, and why do these two results count once?
2. What has to be true of the children for two trees to have the same shape?
3. How would you count the shapes with no cleverness at all? Show `compare-all`, then step through it.
4. In the third tree, which child pairs with which? Does it matter which equal child you take?
5. What work is done again each time two trees are compared?
6. Suppose each child already had a number for its shape. What would you need to know to decide if two parents match?
7. The same numbers may come in another order. How do you make the order stop mattering? Show `numbering`, then step through it.
8. Which number does every leaf get, and why?
9. What does one pick boil down to now? Show `count-numbers`, then step through it.
10. Why must every pick use the same dictionary?

## Traps

- **Leaving the child numbers in the order given.** Ask: "If you swap the root's children, is it another shape?" Let them run `mirror-trap`.
- **Starting a new dictionary for each pick.** The same number then means different shapes. Let them run `full-seven`.
- **Not treating a lone root as a leaf.** Ask which leaf a one-node tree has. Let them run `single-pair`.
- **Putting the branch in place of the leaf.** The leaf stays, and the branch becomes its child. Let them run `zigzag-branches`.
- **Dropping repeated numbers from a list.** A node with two leaves is not a node with one. Let them run `random-pair`.

## Prerequisites

- Turning a parent array into lists of children.
- Recursion on a tree, children before their parent.
- Dictionaries with lists as keys, and sets.
