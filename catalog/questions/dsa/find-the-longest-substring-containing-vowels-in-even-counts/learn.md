## Pattern

Prefix states. Two positions bound a good stretch when the state at one position matches the state at the other.

## Key insight

Only whether each vowel has been seen an odd number of times matters. Five yes-or-no flags give 32 states. A stretch between two positions has even counts exactly when both ends have the same state. So for each state, the first position where it appears is the best left end to remember.

## Questions that lead there

1. For a stretch from one position to a later one, which counts are you checking?
2. Does the exact count matter, or only whether it is odd or even?
3. How many different states can the five vowels make together?
4. If two positions share a state, what can you say about the letters between them?
5. For a given state, which earlier position gives the longest stretch?
6. Can a stretch of only consonants count?

## Traps

- **Forgetting the letter u.** Ask: "Does a single u change the answer?" Let them run `lone-u`.
- **Keeping the latest position.** Ask: "Which earlier position gives the longest stretch, the first or the most recent?" Let them run `all-same-vowel`.
- **Needing a vowel.** Ask: "Does a stretch with no vowels qualify?" Let them run `rhythm`.

## Prerequisites

- Walking through a string once, keeping a running total.
- Using a few yes-or-no flags packed into one number.
