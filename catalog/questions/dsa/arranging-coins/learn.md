## Pattern

Binary search on the answer. There is no list to search, only the row counts that could be the answer, and a test for each: does this many rows fit in n coins?

## Key insight

More rows always need more coins. So one try settles many counts: if k rows fit, no smaller count can be the largest, and if they don't, no larger count fits either.

## Questions that lead there

1. Show `question`. With 10 coins, how many rows can you complete?
2. What would you do with no cleverness at all? Show `coin-by-coin`, then step through it. How many steps is that for two billion coins?
3. Before you lay a row, can you already tell whether it will be complete?
4. Show `peel`, then step through it. When does it stop? What if the pile holds exactly what the next row needs?
5. The largest n completes 65,535 rows. How many steps does peeling take there?
6. Suppose I ask whether 1,000 rows fit. What would you need to know?
7. Show `two-stairs`, one part at a time. How many coins do k rows need in all?
8. If 7 rows need too many coins, what do you know about 8 rows? If 3 rows fit, can the answer be 2?
9. So which count should we try first? Show `halve-counts`, then step through it. After each step, ask which counts are left.
10. When a count fits, why does low move onto it and not past it?

## Traps

- **A strict comparison.** Ask: "The next row takes every coin you have left. Is it complete?" Let them run `exact-fit-trap`.
- **Trusting the square root of twice n.** Rounded down, it is often one row too high. Let them run `two-coins-trap`.
- **Rounding the middle down.** Ask what the middle of 1 and 2 is, and what low becomes when it fits. The loop never ends. Let them run `two-coins-trap`.
- **Overflow in the total.** Ask how large the product is when 50,000 rows are tried. Let them run `max-coins` with 32-bit integers.
- **Starting high too low.** A top below 65,535 misses the largest answer. Let them run `top-row-exact`.

## Prerequisites

- Binary search in a sorted list.
- Integer division, and a middle that is rounded up.
- The largest value a 32-bit integer can hold.
