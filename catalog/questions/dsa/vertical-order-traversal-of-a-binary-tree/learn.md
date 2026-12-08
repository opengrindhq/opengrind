## Pattern

Give every node a coordinate from its path, then sort by that coordinate. The walk order does not matter once each node knows where it is.

## Key insight

A left child is one column left and one row down, and a right child is one column right and one row down. Once every node has a (column, row) pair, the answer is an ordering problem. The tie-break inside a cell, which is the value, is the part people miss.

## Questions that lead there

1. Give the root a position. Where are its two children?
2. Two nodes share a column. Which one comes first in the answer, and why?
3. Two nodes share the same row and column. What decides the order between them?
4. Could a walk that goes one level at a time, or one branch at a time, give that order without any sorting?
5. What would a sort by three keys produce?

## Traps

- **Ignoring the value tie-break.** Ask: "Two nodes share one cell. Which one does the problem say comes first?" Let them run `tie-trap`.
- **Trusting the walk order.** Ask: "Does a depth-first walk always meet higher nodes first in a column?" Let them run `preorder-trap`.
- **Grouping in discovery order.** Ask: "Which column comes first in the answer?" Let them run `left-chain`.

## Prerequisites

- Binary trees and a walk that visits every node once.
- Sorting by more than one key.
