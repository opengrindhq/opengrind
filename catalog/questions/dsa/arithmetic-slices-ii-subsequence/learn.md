## Pattern

Count by the position where a run ends. Share the work between runs through a table keyed by the step.

## Key insight

A run grows by one value at a time. If you know how many runs of two or more values end at each earlier position with a given step, then each new value adds all of them to the count in one step. Copies of a value at different positions are different runs, so the table must keep positions apart.

## Questions that lead there

1. What is the fewest values a slice can have? Which two values fix its step?
2. How many slices of two values could a new value extend, if they end at the same earlier position with the same step?
3. Does a pair alone count as a slice? Should it be stored, even if it cannot be counted yet?
4. If two copies of one value sit at different positions, are the runs they start the same runs?
5. Write the counts for one new position out loud. What do you add to the answer, and what do you store there?

## Traps

- **Counting only triples.** Ask whether a run of four values in equal steps has a sub-run of three, and whether the whole run counts. Let them run `long-run`.
- **Merging copies of one value.** Ask: "When two copies of 5 sit at different positions, does the table know which copy each count came from?" Let them run `three-equal`.

## Prerequisites

- Arrays and nested loops over pairs of positions.
- Counting with a map or dictionary.
- Subsequences, and what makes two of them different.
