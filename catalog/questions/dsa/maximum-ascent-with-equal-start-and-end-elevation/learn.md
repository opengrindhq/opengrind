## Pattern

Number theory on a repeating block: find the least common multiple through the greatest common divisor, then count whole blocks.

## Key insight

The total climbed must be a multiple of both `up` and `down`. The smallest such total makes the shortest block that ends at the start, and every valid trip has the days of whole blocks.

## Questions that lead there

1. Show `question`. If you end where you started, what must be true of the metres you climb and the metres you descend?
2. Does the order of the ascending and descending days change either total?
3. So how could you find the answer by trying things? Show `every-count`, then step through it.
4. A total can be crossed out for two different reasons. What are they?
5. Look at the rows that end at the start. What repeats?
6. Show `first-meeting` up to the two rows of totals. Which totals can both rows reach? Then show where they meet.
7. How many ascents and how many descents make that first match? How many days is that?
8. How would you work out those two counts without listing any totals? Show `fit-blocks`, then step through it.
9. If some days are left over after the last whole block, what should you do with them?

## Traps

- **Pairing one ascent with one descent.** Ask: "After one of each, are you back at the start?" Let them run `unbalanced-trap`.
- **Skipping the shared factor.** Ask: "With an ascent of 4 and a descent of 6, is 6 ascents and 4 descents the shortest block?" Let them run `example-2`.
- **Sharing the days out as a fraction.** Ask: "What does part of a block leave you with?" Let them run `too-few-days`.

## Prerequisites

- Multiples and factors of whole numbers.
- Integer division and remainders.
- Euclid's algorithm for the greatest common divisor, or the library function for it.
