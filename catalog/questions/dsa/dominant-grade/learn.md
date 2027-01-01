## Pattern

Count each group in one read, and carry the best item of each group along with its count.

## Key insight

A pile of grades is used for two facts only: its size and its highest grade. Both can be updated as each grade arrives, so the piles never need to be stored.

## Questions that lead there

1. Show `question`. Which grade ranks highest here? Is it the answer?
2. What must we know before we can pick a grade?
3. How would you find it with no cleverness, using two piles? Show `deal`, then step through it.
4. Once the bigger pile is known, what do we look for in it?
5. `A` is the highest grade. Is it the smallest or the largest letter?
6. Which facts about a pile did we use? What did we store and never need?
7. When a new grade arrives, how do those facts change? Show `keep`, then step through it.
8. At the step where `A` arrives, what changes? Why is `A` still not the answer?
9. What should happen when the counts are equal? Show `tie`, then step through it.

## Traps

- **Returning the highest grade of all.** Ask which side it is on, and whether that side won. Let them run `example-2`.
- **Sending a tie to the low side.** A plain "otherwise low wins" also catches equal counts. Let them run `tie-trap`.
- **Taking the largest letter.** `A` is the smallest letter and the highest grade. Let them run `abc-repeat`.
- **Counting different letters.** Repeats count, so five `E`s are five grades. Let them run `one-a-many-e`.

## Prerequisites

- Looping over a string and comparing characters.
- Keeping a count and a smallest value while looping.
