## Pattern

Greedy with one choice fixed first. Try the last pair both ways, then settle every other index on its own.

## Key insight

Once the last pair is chosen, each list has a fixed limit: its last value. Each other index then stays if it fits, swaps if it must, or rules out the case. No index affects another.

## Questions that lead there

1. Show `question`. What does one swap change, and what stays where it is?
2. How would you find the answer with no cleverness at all? Show `every-set`, then step through it.
3. How many sets of swaps are there for 30 indices? For 1,000?
4. Look at one index in the middle. Which values does it have to be compared with?
5. What are the possible last values of the two lists? How many cases is that?
6. Suppose the last pair stays. What can happen at one other index? List the outcomes.
7. Does swapping one index change what another index may do?
8. Show `two-cases`, then step through it. Why does the second row start at 1?
9. What if an index fits neither way? Show `no-way`, then step through it.

## Traps

- **Never swapping the last pair.** Ask: "Could a swap at the end save swaps elsewhere?" Let them run `last-swap-helps`.
- **Forgetting to count the last swap.** Ask what the second case has already spent before index 0. Let them run `huge-values`.
- **Taking the first case that works.** Ask whether the other case could be cheaper. Let them run `pair-of-twos`.
- **Asking for strictly smaller values.** A value equal to the last one is fine. Let them run `all-equal`.
- **Swapping without checking that it fits.** Ask what the swap puts in the other list. Let them run `impossible-pair`.

## Prerequisites

- Arrays and a single pass over them.
- Finding the largest value in a list.
