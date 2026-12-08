## Pattern

Incremental state maintenance over element-wise updates.

## Key insight

When each update affects only one position in an array, avoid recalculating aggregate properties from scratch. Subtract the old value's contribution if it previously matched the condition, apply the update, and add the new value's contribution if it now matches.

## Questions that lead there

1. How many elements change in each query?
2. If you know the sum of all even numbers before a query, how does modifying `nums[index]` alter that sum?
3. What are the four possible transitions between old and new parity?
4. How can you express the net change for each of those four cases in O(1) time?

## Traps

- **Ignoring parity changes from odd updates.** Adding an odd number to an odd element turns it even, and adding an odd number to an even element turns it odd. Check `parity-flip-trap`.
- **Double counting existing even values.** If an even element remains even after an addition, you must account for its previous contribution rather than blindly adding its new value. Check `already-even-trap`.
- **Array with no even elements.** When no elements are even, the sum of even elements is 0, not null or undefined. Check `single-odd-stays-odd`.

## Prerequisites

- Parity checks and integer arithmetic.
- Maintaining running aggregates across array updates.
