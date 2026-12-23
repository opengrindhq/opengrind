## Pattern

Depth-first walk of a search tree that skips the sides its order rules out, also called pruning.

## Key insight

A node's left side holds only smaller values, and its right side only larger ones. So a value of `low` or less rules out the left side, and a value of `high` or more rules out the right. A node out of range can still have values in range on its other side.

## Questions that lead there

1. Show `question`. Which nodes are in range? Do the ends count?
2. How would you find the total without using the order of the tree? Show `collect-all`, then step through it.
3. How many of those visits added something? What did the visits on the root's right side find?
4. The root is 50 and `high` is 35. What do you know about every value on its right?
5. So what can you skip, without looking inside? What about its left side?
6. Now a node smaller than `low`, such as 10. Which side is ruled out, and which one could still hold a value in range?
7. What if the value equals `high`? Is it added? Is its right side worth a visit?
8. Put the rules together: when do you add a value, and when does each child go on the stack? Show `skip-sides`, then step through it.
9. When does this still visit every node?

## Traps

- **Stopping at a node out of range.** Ask: "The node is out of range, but what could be under it?" Let them run `trap-blocked-parent`.
- **Leaving out the ends.** Ask whether a value equal to low counts. Let them run `low-equals-high`.
- **Forgetting the upper end.** Ask what happens to a value larger than high. Let them run `mid-range`.

## Prerequisites

- Binary trees, and walking them with a stack.
- The search tree rule: smaller values to the left, larger to the right.
