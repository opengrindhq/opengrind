## Pattern

A question that asks about every case can be settled by one case that always fails. Look at the end of the range first.

## Key insight

The largest base, `n - 2`, goes into `n` once with 2 left over. The digits are 1 and 2, which differ, so that base fails for every `n` from 5 up. In base 2, 4 is `100`, so it fails too.

## Questions that lead there

1. Show `question`. What must be true of every row for the answer to be true?
2. How do you find the digits of 15 in base 2? Show `peel-digits`, then step through it.
3. Base 2 passed. Why can't we stop there, and why can we stop at base 3?
4. Would checking the first two bases be enough? Show `past-three`, then step through it.
5. How many failing bases do you need to answer `false`?
6. Which base is easy to work out for any `n`? Write 5 in its largest base.
7. Now do 6 and 7. What changes, and what stays the same? Show `largest-base`, then step through it.
8. Can 2 be left over in every base? Which `n` has a largest base too small for that? Show `smallest-n`.
9. So what does the function return, and does it need to look at `n`?

## Traps

- **Checking only base 2.** Ask: "Does a palindrome in base 2 tell you anything about base 3?" Let them run `base-two-trap`.
- **Trusting the first few bases.** Ask which bases were skipped. Let them run `two-three-trap`.
- **Leaving out base `n - 2`.** Then 5 is checked in base 2 only and passes. Let them run `example-1`.
- **Forgetting `n = 4`.** Ask what the digits are when the base is 2. The answer is still false, but for a different reason. Let them work through `smallest-allowed` by hand.

## Prerequisites

- Writing a number in another base by dividing again and again.
- Checking that a list of digits is a palindrome.
