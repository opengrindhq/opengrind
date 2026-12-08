## Pattern

Running totals taken modulo a number, and a search for two positions whose totals leave the right remainder.

## Key insight

The sum of the run between two positions is the difference of the two running totals. So the run's remainder is the difference of the two running remainders. You only need the most recent position for each remainder, because the most recent one gives the shortest run.

## Questions that lead there

1. What must the remainder of the removed run be, once you know the total's remainder?
2. If the running total has remainder a at one position and b at a later one, what is the remainder of the run between them?
3. For the current position, which earlier remainder do you need?
4. Among the earlier positions with that remainder, which one gives the shortest run?
5. What happens when the run would be the whole list?

## Traps

- **Matching the exact sum.** Ask whether the run's sum must equal the remainder, or only leave the same remainder. Let them run `exact-trap`.
- **Remembering the first position.** Ask which earlier position gives the shortest run. Let them run `first-index-trap`.
- **Removing everything.** Ask what the rule says about the whole list. Let them run `whole-trap`.

## Prerequisites

- Modular arithmetic and remainders.
- Running totals of a list.
- Dictionary lookups.
