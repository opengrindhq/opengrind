## Pattern

Read each search tree smallest first, then walk two sorted lists together in one pass.

## Key insight

A search tree already holds its values in order. Once both are written out in order, the smaller of two different values can't match anything left in the other list, so it can go.

## Questions that lead there

1. Show `question`. The second entry of the first list is 2. Which two entries are its children?
2. One of those is missing. Does a missing child take entries of its own? Show `read-list`, then step through it.
3. What is the simplest way to find the shared values? How many comparisons is that for two trees of 10,000 nodes?
4. What do we know about a search tree that this ignores?
5. Take one node. Which values must be written before it, and which after?
6. So when may the root write its value? Show `smallest-first`, then step through it.
7. Now there are two sorted lists. Their first values are 2 and 1. Could the 1 match anything later in the first list?
8. So which value can we drop, and what does that rule out? Show `drop-smaller`, then step through it.
9. When two values are equal, why can we move on in both lists?
10. When can we stop?

## Traps

- **Treating a missing child as a value.** Ask what a -1 entry stands for. Let them run `nulls-only-shared`.
- **Reading children from fixed positions, as in a full tree.** Ask where the entries after a missing child belong. Let them run `gap-in-list`.
- **Moving on in both lists when the values differ.** Ask whether the larger value could still match. Let them run `example-3`.
- **Comparing the lists in the order given.** They are listed level by level, not from smallest to largest. Let them run `same-tree-twice`.
- **Walking with recursion.** Ask how many calls are open at the bottom of a chain of 10,000 nodes.

## Prerequisites

- Binary search trees: smaller values on the left, larger on the right.
- A queue, where the first in is the first out, and a stack, where the last in is the first out.
- Big-O for one pass over a list.
