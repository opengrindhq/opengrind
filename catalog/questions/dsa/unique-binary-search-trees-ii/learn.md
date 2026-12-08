## Pattern

Build every answer by choosing a root and recursing on what is left on each side. The answer is a list of every valid structure, so the count grows quickly and the method must produce each one exactly once.

## Key insight

With the root fixed, the search-tree rule decides which values go left and which go right. Each side is the same problem on a smaller range. Every left choice can combine with every right choice, so the answer is the full set of pairs, not one pair per root.

## Questions that lead there

1. For three values, how many trees have 1 at the root? How many have 3 there?
2. Once the root is chosen, which values must sit on its left and which on its right?
3. If the left side has two possible shapes and the right side has two, how many trees does that root give?
4. What should a range with no values produce, and why does that matter for a node with no child?
5. Does the same problem appear again on the smaller ranges?

## Traps

- **Taking only one right side.** Ask: "For root 1 with n = 3, how many shapes can the right side take?" Let them run `n-three`.

## Prerequisites

- Binary trees and the search-tree order.
- Recursion that returns a list of results.
- Pairing every choice on one side with every choice on the other.
