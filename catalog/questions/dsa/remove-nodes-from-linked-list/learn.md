## Pattern

A rule about what comes after each item. When every answer depends on the items to its right, walk from the right.

## Key insight

Walking from the end, the largest value seen so far is the largest value after the current node. So one comparison tells you whether the node stays, and no node ever needs to look again.

## Questions that lead there

1. Which nodes can you decide about right away, without looking at anything else?
2. For a node in the middle, what does it depend on?
3. If you could see every value after a node at once, which single number would decide its fate?
4. How do you get to the end of a singly linked list first?
5. Once you have walked from the end, how do the kept nodes end up in their original order?

## Traps

- **Looking only at the next node.** Ask whether a bigger value can sit further along. Let them run `one-step-trap`.
- **Reading the rule from the front.** Ask whether a node is removed by what came before it. Let them run `forward-max-trap`.
- **Equal values.** Ask whether an equal value after a node removes it. Let them run `all-equal`.

## Prerequisites

- Walking and relinking a singly linked list.
- Reversing a linked list in place.
- Keeping a running maximum.
