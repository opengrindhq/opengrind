## Pattern

Rearranging items so that equal items never touch, when the most common item is the risk.

## Key insight

If the most common barcode fills every other slot first, its copies never touch. The other barcodes fill the remaining slots in blocks, and no block can be long enough to meet itself.

## Questions that lead there

1. If one barcode appears more often than all the others together, what goes wrong with a plain left-to-right fill?
2. In a row of length n, what is the most copies of one barcode that can sit with no two touching?
3. Where could those copies go, so none of them is next to another?
4. After the most common barcode, what should come next in the row?
5. If you fill the even positions with a run of one value and then the odd positions with the next run, what must be true for no two equal values to touch?

## Traps

- **Sorting by value.** Ask: "Does a sort by value put the most common barcode first?" Let them run `trap-values`.
- **Keeping the input order.** Ask: "Why would the order you were given keep equal barcodes apart?" Let them run `short-trap`.

## Prerequisites

- Counting with a map.
- Sorting with a custom key.
- Slicing a list into even and odd positions.
