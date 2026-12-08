## Pattern

Add up a quantity over all contiguous pieces by counting how many pieces each element controls, using the nearest larger or smaller neighbours.

## Key insight

The gap of a piece is its largest value minus its smallest, so the total splits into two sums: the largest values over all pieces and the smallest values over all pieces. Each value is the largest of exactly the pieces that stretch no further than its nearest bigger neighbours, which a stack finds in one pass.

## Questions that lead there

1. How many contiguous pieces does a list of n values have? What does checking each one cost?
2. For one piece, can you get its gap from the gap of the piece one value shorter?
3. Could you split the total into a sum of largest values minus a sum of smallest values?
4. For one value, which pieces is it the largest of? Where do they start and end?
5. How do you find, for every value at once, the nearest bigger value on each side?
6. What do you do with ties, so that a piece is not counted twice?

## Traps

- **Taking the smallest value from the start of the piece.** Ask what happens to the smallest value when the piece grows. Let them run `trap-min-fixed`.
- **Letting equal values both claim a piece.** Ask who should get the credit when two values are the same. Let them run `trap-ties`.

## Prerequisites

- Nested loops over the start and end of a range.
- Stacks, and the idea of a nearest greater element.
- Keeping a running largest and smallest value as a window grows.
