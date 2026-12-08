## Pattern

A question that asks "for every case" sometimes has a shape that settles every case at once. Look at the extreme case before you check the middle ones.

## Key insight

The largest base in range makes `n` a two-digit number, `1` then `2`. Those digits differ, so that base always fails, and so the answer is false for every `n` in range.

## Questions that lead there

1. What does checking every base cost, and does the answer need every base?
2. Pick the largest base in range. How many digits does `n` have in it?
3. If `n` has two digits in that base, what are they, and do they read the same both ways?
4. Does that hold for every `n` in range, or only for some?
5. Then what does the function have to return?

## Traps

- **Checking only base 2.** Ask: "Does a palindrome in binary tell you anything about base 3?" Let them run `base-two-trap`.
- **Checking a few bases and trusting them.** Ask which bases you skipped and whether one of them could fail. Let them run `two-three-trap`.

## Prerequisites

- Writing a number in another base by repeated division.
- Checking that a list of digits reads the same both ways.
