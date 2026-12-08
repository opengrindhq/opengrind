## Pattern

Trial division with a stop point: remove each small factor completely, then check what is left.

## Key insight

After every factor up to the square root is removed, anything left above 1 has no smaller factor. So it is prime, and it is bigger than every prime removed before it.

## Questions that lead there

1. Which numbers could divide n, and in what order would you try them?
2. Once you find a prime factor, what is still left in n?
3. How many times can one prime divide n?
4. Suppose you stop searching at some point. What must be true about whatever is left over?
5. If the leftover has no factor below d, how big can its smallest factor be?

## Traps

- **Stopping at the first prime.** Ask: "Is the first factor always the biggest one?" Let them run `trap-smallest`.
- **Forgetting the leftover.** Ask what happens to a large prime that never gets divided out. Let them run `trap-leftover`.
- **Searching only to the square root of the original number.** Ask whether the largest prime can be above that point. Let them run `trap-root`.
- **The number 1.** It has no prime factor, so the answer is -1. Let them run `example-3`.

## Prerequisites

- Integer division and remainders.
- What a prime number is.
- Why a loop with a stop condition can be correct without checking every value.
