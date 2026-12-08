## Pattern

Connected components traversal on an undirected grid graph.

## Key insight

Since moving back and forth through visited water cells has no penalty, starting at any water cell allows collecting all fish in its connected component. The problem is equivalent to finding the connected component of positive cells with the maximum sum.

## Questions that lead there

1. Can the fisher return to a cell they already visited after collecting its fish?
2. If the fisher can freely walk back and forth between adjacent water cells, can they reach every water cell in that connected group?
3. How can you visit every cell in a connected component without revisiting cells infinitely?
4. How do you find the maximum sum across all disconnected groups of water cells?

## Traps

- **Backtracking simple path search.** Unmarking visited cells restricts movement to simple paths, missing fish in branching components. Test: `branching-water-trap`.
- **Considering only single cells.** Returning the maximum single cell value misses adjacent water pools. Test: `two-adjacent-cells`.
- **All-land grids.** Grids containing no water cells must return zero rather than failing or uninitialized values. Test: `all-zeros-matrix`.
- **Cycles in water pools.** Ring-shaped water components cause infinite loops without a visited set or in-place marking. Test: `ring-of-water`.

## Prerequisites

- Grid traversal (DFS or BFS).
- Connected components in graphs.
- Visited tracking in 2D arrays.
