## Pattern

Set the exact matches aside, count what is left of each colour, then use those counts up.

## Key insight

Where a free colour sits in the original never matters, only how many of that colour are free. Exact matches stay out of the counts, so no position can score twice.

## Questions that lead there

1. Show `question`. Which positions score 2 points?
2. The guess has a B and an R left over. Why does neither score?
3. How would you find the 1-point matches with no cleverness at all? Show `pairing`, then step through it.
4. The guess starts with R, and the original has an R. Why does it score nothing?
5. The original has two free Gs. Does it matter which one the guess's G takes?
6. So what is enough to know about each colour of the original? Show `tally`, then step through the first pass.
7. Why does the exact match leave the counts alone?
8. A guess colour finds a count above zero. What two things must happen? Step through the second pass of `tally`.
9. What goes wrong if you count and pay in the same pass?

## Traps

- **Counting an exact match again as a shared colour.** Ask: "Can one original R give 2 points and then 1 more?" Let them run `one-exact-few-shared`.
- **Forgetting to lower the count.** Ask: "How many guess Gs can one original G pay for?" Let them run `mixed-counts`.
- **Counting and paying in the same pass.** Ask: "What if the colour you need comes later in the original?" Let them run `example-4`.

## Prerequisites

- Reading two strings by position in one loop.
- Keeping one count for each letter, in a map or an array.
