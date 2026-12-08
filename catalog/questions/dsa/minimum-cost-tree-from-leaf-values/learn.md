## Pattern

Join the cheapest piece first, and keep the pieces that are still waiting in order with a stack.

## Key insight

The smallest leaf is never the largest value on its side once a bigger leaf sits next to it. So the cheapest join for that leaf is with its smaller neighbor. Once it is joined, it can be dropped from the list, and the same argument applies to what is left. A stack that holds the waiting leaves in decreasing order does all these joins in one pass.

## Questions that lead there

1. With three leaves, which two trees are possible? What does each one cost?
2. Which leaf is the cheapest to join first? Which neighbor should it join?
3. Why is a join with the bigger neighbor never better? Think about which number gets multiplied.
4. After a join, does the other neighbor's value change?
5. How can a stack keep the leaves that are still waiting, so each one is joined at most once?

## Traps

- **Joining the smallest leaf to its right neighbor.** Ask: "What if the right neighbor is the bigger one?" Let them run `right-trap`.
- **Joining the leaves from left to right.** Ask: "Does it matter which leaves are joined first?" Let them run `left-trap`.

## Prerequisites

- Full binary trees and the difference between leaves and internal nodes.
- Stacks and the idea of keeping values in order as they arrive.
- Interval thinking: a split of a range is a split into two smaller ranges.
