## Pattern

A rule about what comes after each item. When every answer depends on the items to its right, walk from the right and keep a running maximum.

## Key insight

Walking from the last node, the largest value seen so far is the largest value after the current node. So one comparison decides each node, and nothing is looked at again.

## Questions that lead there

1. Show `question`. Which nodes go, and which value removes each one?
2. How would you decide one node with no cleverness at all? Show `scan-ahead`, then step through it.
3. Of all the values after a node, which single one settles it?
4. How many values does that look at for 100,000 nodes?
5. Look at the bottom row when it is full. How does each number relate to the one on its right?
6. Which node can you decide without looking at anything? And if you start there, what do you know when you reach the next one to its left?
7. The links lead only forward. How could the last node come first? Show `turn-links`, then step through it.
8. Why must the next node be saved before a link changes?
9. Now decide every node with one comparison each. Show `walk-back`, then step through it.
10. The walk meets the kept nodes last to first. How do they end up in their original order?

## Traps

- **Looking only at the next node.** Ask whether a greater value can sit further along. Let them run `one-step-trap`.
- **Reading the rule from the front.** Ask whether a node is ever removed by what came before it. Let them run `forward-max-trap`.
- **Dropping equal values.** Ask whether an equal value after a node removes it. Let them run `all-equal`.
- **Adding kept nodes at the end of the answer.** Ask which kept node the walk meets first. Let them run `falling`.

## Prerequisites

- Walking a singly linked list.
- Changing a node's link without losing the rest of the list.
