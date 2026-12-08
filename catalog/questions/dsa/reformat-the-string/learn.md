## Pattern

Split the items into two kinds, then place them so that no two neighbours share a kind.

## Key insight

Only the sizes of the two kinds decide whether an arrangement exists. If they differ by more than one, one kind can't be kept apart. If they differ by one, the bigger kind must lead. Otherwise the order inside each kind doesn't matter, so any pairing works.

## Questions that lead there

1. Which two kinds do the characters fall into? What decides whether no two neighbours can match?
2. If one kind has two more characters than the other, where would the extra ones go?
3. When the counts differ by one, which kind has to be at the start and at the end?
4. Once you know which kind goes first, how do you use the two groups?

## Traps

- **Always starting with a letter.** Ask what happens when there are more digits than letters. Let them run `digits-lead`.
- **Skipping the size check.** Ask what the arrangement looks like when one kind has far more characters. Let them run `letters-far-ahead`.

## Prerequisites

- Walking a string and sorting its characters into groups.
- Counting the items in a group.
