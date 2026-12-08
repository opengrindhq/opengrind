## Pattern

Count a property of each number in a range, then test that count against a fixed rule.

## Key insight

The count of set bits for any number here is small. That makes the prime test a lookup on a short list, and the work is the counting alone.

## Questions that lead there

1. Write 20 in binary. How many ones does it have?
2. Which counts of ones are prime? Is 1 among them?
3. What is the largest number of ones a number up to a million can have?
4. Once you have the count, how do you decide whether it counts toward the answer?
5. Does the range include its right end?

## Traps

- **Calling 1 prime.** Ask: "Is 1 a prime number?" Let them run `one-alone`.
- **Leaving out the right end.** Ask: "Is right inside the range?" Let them run `two-to-five`.
- **Counting digits instead of ones.** Ask: "How many ones does 524288 have, and how many digits?" Let them run `bit-length-trap`.

## Prerequisites

- Binary representation of whole numbers.
- Prime numbers up to about twenty.
