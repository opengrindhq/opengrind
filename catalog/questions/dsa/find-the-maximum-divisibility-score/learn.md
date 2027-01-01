## Pattern

Score every candidate with a full count, and keep only the best so far, with a clear rule for ties.

## Key insight

A divisor that has lost once can never win later. So one kept divisor and its score are enough, as long as a tie goes to the smaller divisor.

## Questions that lead there

1. Show `question`. Pick one divisor. How would you work out its score by hand?
2. How can code tell that a divisor goes into a number evenly? Show `every-remainder`, then step through the first row.
3. Does one divisor's score tell you anything about another's?
4. How many divisions is that for 1000 numbers and 1000 divisors? Is that too many?
5. All the scores are written down, and two are the highest. Which divisor do we return? Show `choose-smallest`, then step through it.
6. If a divisor has already lost to another, could it still be the answer later?
7. So what do we have to remember as we go? Show `best-so-far`, then step through it.
8. When exactly does a new divisor take over? Ask for both cases.
9. What should the best score start at, if every divisor might score 0?

## Traps

- **Keeping the first of the tied divisors.** Ask: "Two divisors have the same score. What does your comparison do?" Let them run `tie-listed-first`.
- **Starting the best score at 0.** With the best divisor starting at -1, nothing takes over when every score is 0. Let them run `nothing-divides`.
- **Dividing the wrong way round.** `d % x` asks whether the number goes into the divisor. Let them run `repeated-values`.

## Prerequisites

- Loops inside loops.
- The remainder operator, `%`.
- Keeping the largest value seen so far in one pass.
