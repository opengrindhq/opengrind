## Pattern

Sort, then a binary search for where each block ends, with prefix sums to add up a block in one subtraction.

## Key insight

In order of size, the packages that take the same box size sit side by side. Their waste is box size times count, minus their total size.

## Questions that lead there

1. Show `question`. If you had to use the second supplier, which box would each package get?
2. Each size comes in any number. Can one package's choice spoil another's?
3. So how would you find each supplier's waste with no cleverness? Show `one-by-one`, then step through it.
4. Why is the first supplier out after one package?
5. How many looks is that for 100,000 packages and 100,000 boxes?
6. Show `side-by-side` in the order given. Which packages take the same box size? Now show them by size. What changed?
7. One box size serves a whole block. How much room do its boxes have? What else do you need, to know the waste?
8. How do you find where the block ends, when the packages are sorted?
9. How do you get the total size of a block without adding it up each time? Show `blocks-run`, then step through it.
10. What happens to a package that is larger than every box? Show `pick-supplier`, then step through it.

## Traps

- **Skipping the largest-box check.** Ask: "Which block is the largest package in?" Let them run `oversize-package`.
- **Taking the modulo before comparing.** Ask whether a larger total can have a smaller remainder. Let them run `mod-before-min`.
- **Leaving the box sizes in the order given.** Each block starts where the last one ended, so the sizes must go up. Let them run `unsorted-boxes`.
- **Ending the block before a package equal to the box.** A package exactly as large as the box fits in it. Let them run `exact-fit`.

## Prerequisites

- Sorting, and a binary search for the first item larger than a value.
- Running totals of a list, and getting the sum of a stretch from two of them.
