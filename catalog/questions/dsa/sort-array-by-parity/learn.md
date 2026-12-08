## Pattern

Split a list into two groups in one pass, with a pointer working in from each end.

## Key insight

A value at the left end is in its group when it is even, and a value at the right end is in its group when it is odd. When both ends hold a value in the wrong group, one swap fixes both, and neither pointer needs to revisit that spot.

## Questions that lead there

1. What must be true of the final list? Does each group need any particular order?
2. If you sorted by parity alone, what extra work would you do? Is that work needed?
3. Look at the left end. When can you move past it for good?
4. Look at the right end. When can you move past it for good?
5. What do you do when both ends are in the wrong group?
6. How many steps can the pointers take before they meet?

## Traps

- **Sorting by value.** Ask: "In nine, eight, one, two, does the one have to come after the two?" Let them run `sorted-trap`.
- **Filling both groups from the front.** Ask: "Where should the first odd number go once two evens are already written?" Let them run `offset-trap`.

## Prerequisites

- Index arithmetic on arrays.
- The remainder operator, for telling even from odd.
- Swapping two values.
