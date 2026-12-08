## Pattern

Count each candidate once per group. Build a set of candidates for each group, then add those sets together.

## Key insight

A user who matches a pattern many times is still one user for that pattern. Keep one set of patterns per user, so repeats collapse before any counting happens.

## Questions that lead there

1. How many ways can one user visit three pages in order?
2. If a user repeats a pattern, how many users does that pattern gain?
3. Where should each user's matches go so that repeats do not add up?
4. When two patterns tie, which rule decides?

## Traps

- **Counting raw matches.** Ask how many times one user matches the pattern. Let them run `repeat-user-trap`.
- **Requiring adjacent visits.** Ask whether the other visits in between change the match. Let them run `gaps-between-visits`.
- **Taking the first tie.** Ask what the statement says about ties. Let them run `lex-smaller-loses` and `lex-tie-two-users`.

## Prerequisites

- Dictionaries and sets.
- Listing combinations of a few items in order.
