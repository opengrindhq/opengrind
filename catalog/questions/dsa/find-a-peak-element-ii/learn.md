## Pattern

Binary search over matrix columns combined with 1D linear search for the column maximum.

## Key insight

In 1D peak finding, stepping toward a greater neighbor guarantees finding a peak. In 2D, if we select the global maximum of column mid, vertical neighbors are already dominated. If a horizontal neighbor is strictly larger, a path of increasing values cannot escape back across column mid, guaranteeing that a peak exists on that side.

## Questions that lead there

1. How do you find a peak in a 1D array in O(log n) time?
2. If you pick an arbitrary cell in 2D and follow increasing neighbors, will you always reach a peak?
3. If you fix a column, which entry is the safest candidate to test against horizontal neighbors?
4. If the column maximum is smaller than its left neighbor, why can we discard the entire right half?
5. What happens if you pick a local 1D peak of the column instead of its global maximum?

## Traps

- **Picking a local vertical peak instead of the column maximum.** Ascending paths could cross back across the column, failing `trap-local-column-peak`.
- **Stepping toward the smaller neighbor.** Binary search must advance toward strictly larger values, or it fails `trap-wrong-direction`.
- **Handling a single row or single column matrix.** Boundary checks on vertical or horizontal neighbors can throw index errors on `single-row` or `single-column`.
- **Assuming the peak is always in the interior.** Corner cells with high values are valid peaks, as in `corner-peak-top-left`.

## Prerequisites

- 1D binary search on peak elements.
- Matrix traversal and orthogonal neighbor indexing.
