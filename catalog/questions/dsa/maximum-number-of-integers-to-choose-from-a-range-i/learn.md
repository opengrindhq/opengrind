## Pattern

Take the smallest available values first, and stop at the first one that breaks the limit.

## Key insight

For a fixed count, the smallest available numbers give the smallest total. So the best answer is the longest run of the smallest available numbers whose total fits. Once one number does not fit, no larger number can fit either.

## Questions that lead there

1. If there were no banned numbers, which numbers would you pick to get as many as possible under the limit?
2. What changes when some of those numbers are banned?
3. Suppose the next number would push the total over the limit. Could a bigger number later still fit?
4. So what can you say about everything after the first number that does not fit?
5. How can you check whether a number is banned without scanning the whole list each time?
6. What is the total work for n numbers and m banned values?

## Traps

- **Choosing the largest numbers first.** Ask: "Does a big number leave room for more small ones?" Let them run `largest-first-trap`.
- **Stopping at the first banned number.** Ask: "Does a banned number stop the walk, or just remove itself?" Let them run `gap-trap`.

## Prerequisites

- Sets for fast membership tests.
- A single loop with a running total.
- Recognising when a sorted sequence means later values are all too big.
