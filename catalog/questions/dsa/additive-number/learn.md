## Pattern

Guess the start, then let the rule force the rest. Two numbers at the start decide every later number, so the search is over the start only.

## Key insight

Once the first two numbers are known, each later number is their sum. So try each way of cutting the first two numbers, and check the rest of the string against those sums.

## Questions that lead there

1. Once the first two numbers are known, is the third number a free choice?
2. What must the third number equal?
3. How can you tell whether the next digits match that number?
4. Roughly how many ways are there to cut the first two numbers in a 35-digit string?
5. Which cuts does the leading-zero rule forbid?
6. When can you stop early for a cut?

## Traps

- **Allowing a leading zero on the second number.** Ask: "Is 02 a valid number in the sequence?" Let them run `leading-zero-trap`.
- **Insisting that the first two numbers have the same length.** Ask: "Does the rule say anything about the lengths?" Let them run `equal-length-trap`.
- **Allowing a leading zero on the first number.** Ask: "Is 02 a valid first number?" Let them run `leading-zero-first`.
- **Rejecting the number 0.** Ask: "Is 0 by itself allowed?" Let them run `zeros-short`.

## Prerequisites

- Reading a string as numbers cut at chosen places.
- Adding two numbers written as digits, including carries.
- Trying choices one at a time and backing out of a choice that fails.
