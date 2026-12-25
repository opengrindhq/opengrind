## Pattern

Digit DP on bits: walk the limit from its top bit, and at each 1 count every number that drops below the limit there.

## Key insight

Put a 0 where `n` has a 1, and the number is below `n` whatever follows. The lower bits are then free, and how many good patterns they have depends only on how many bits there are.

## Questions that lead there

1. Show `question`. Which of these numbers have two 1s side by side?
2. How could you test one number without looking at its bits one by one? Show `every-number`, then step through it.
3. How many tests is that when n is a billion?
4. Forget n. How many patterns of one bit are allowed? Of two bits?
5. If a pattern starts with 0, what can follow? If it starts with 1, what must come next? Show `patterns`, then step through it.
6. Take n equal to 10, which is 1010. Compare a number with it from the top. What makes the number smaller?
7. Once a number is smaller, what must its remaining bits avoid? Do the bits above matter?
8. Show `walk` and step through it. What does a 1 in n add, and what does a 0 add?
9. The walk reached the end. Which number is not counted yet, and does it qualify?
10. What if n has two 1s in a row? Show `stop`, then step through it. Why is it safe to stop?

## Traps

- **Forgetting n itself.** When every bit is matched and no pair came up, one number is left uncounted. Let them run `single-bit`.
- **Walking on past a pair of 1s.** Every number that still matches n has that pair, so the later places add numbers that are not allowed. Let them run `three`.
- **Stopping before adding at the second 1.** A 0 in its place still gives good numbers below n. Let them run `example-1`.
- **Using the count for one bit too many.** The bit that became 0 is fixed, so only the bits below it are free. Let them run `example-2`.

## Prerequisites

- Writing a number in binary, and shifting it right by one place.
- Building a list where each entry is the sum of the two before it.
