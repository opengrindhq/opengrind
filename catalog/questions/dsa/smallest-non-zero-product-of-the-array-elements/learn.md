## Pattern

Find what an operation can't change, here a sum, and push each pair to its extreme. The equal factors that result are multiplied with fast exponentiation, also called repeated squaring.

## Key insight

A swap keeps the sum of the two entries. Entries with opposite digits add up to the largest entry, so every pair has the same fixed sum. For a fixed sum the most lopsided split has the smallest product: 1 and the largest minus one. The largest entry has no partner and stays.

## Questions that lead there

1. Show `question`. Which two entries changed in the swap, and what happened to their sum?
2. Can a swap ever change the sum of the two entries?
3. Take 2 and 5, written `010` and `101`. What do you notice about their digits, and what do they add up to?
4. Which entry has no such partner, and why?
5. Three pairs of numbers add up to 7: 1 and 6, 2 and 5, 3 and 4. Which has the smallest product? Why can't you go further, to 0 and 7?
6. Show `opposite-pairs`, then step through it. Which digits have to be swapped to turn 3 and 4 into 1 and 6?
7. How many pairs are there for `p = 3`? For any `p`? How many is that when `p` is 60?
8. What does every pair give? So do you have to visit the pairs at all?
9. For `p = 4` there are seven 14s to multiply. If you work out one 14 × 14, which other products do you know? Show `square-pairs`, then step through it.
10. What happens to a copy with no partner? What is still missing when no copies are left?
11. How many rounds does `p = 60` take?

## Traps

- **Forgetting the largest entry.** Ask: "Which entry had no partner, and is it still in the product?" Let them run `example-4`.
- **Counting one pair too many.** Ask: "What would the largest entry's partner be?" Let them run `one-bit`.
- **Products in a 32-bit integer.** Ask: "How large can two remainders multiplied together get?" Let them run `five-bits`.
- **Powers of two in a 32-bit integer.** Ask: "How large is the largest entry when p is 33?" Let them run `thirty-three-bits`.
- **One multiplication for each pair.** The answer is right, but a large p takes too long. Let them run `largest-p`.

## Prerequisites

- Writing a number in binary, and what each digit is worth.
- The remainder of a division, and taking it after each multiplication.
- A loop that updates more than one variable.
