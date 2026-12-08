## Pattern

Count by state, one day at a time. Each day only depends on a few facts about the days before it, so keep one count for each combination of those facts.

## Key insight

The rules only look at two things from the past: how many absences there have been, and how many late days end the record. Absences can only be 0 or 1 (a second one ends the record), and late runs can only be 0, 1 or 2. That is six combinations, so six counts carry the whole calculation.

## Questions that lead there

1. How many strings of three letters are there for a record that is n days long? How many would a brute force have to check for 100,000 days?
2. Which days does the late rule look at? Does an absent day break a run of late days?
3. If you know the record up to yesterday, what do you need to know to decide what today can be?
4. How many different values can those facts take?
5. Can you move from the counts for one day to the counts for the next?

## Traps

- **Forgetting the modulo.** Ask: "How big does the exact count get after forty days?" Let them run `forty-days`.
- **An absent day that keeps a late run going.** Ask: "After an absent day, how many late days in a row does the record end with?" Let them run `four-days`.

## Prerequisites

- Counting with a loop over days.
- Modular arithmetic: reducing a sum as you go.
