## Pattern

Choosing the most non-overlapping pieces from a set of candidate intervals, where each letter gives one small interval to fill.

## Key insight

For each letter, the smallest good substring that holds it starts from its first occurrence and ends at its last, then widens until every letter inside has all its occurrences inside. Any good substring that holds that letter contains this widened span, so only one candidate per letter matters. With at most 26 candidates, the rest is choosing the best set that does not overlap, comparing count first and total length second.

## Questions that lead there

1. Take one letter, say the first one in the string. Which substrings holding it are good? Where must they start and stop?
2. If a substring stops at the first occurrence of that letter, what can go wrong?
3. Once a substring reaches one occurrence of a letter, what else must it contain? Which other letters does that pull in?
4. When does the widening stop? How would you check that it has stopped?
5. Once you have one candidate per letter, how would you pick several that do not share a position?
6. When two choices have the same count, which one does the statement want?

## Traps

- **Raw spans.** The candidate uses a letter's first-to-last range as it stands. Ask whether that range holds every occurrence of the letters inside it. Let them run `efebf`.
- **Count only.** The candidate maximizes the count and ignores total length on a tie. Ask which choice the statement wants when two sets have the same count. Let them run `tie-by-length`.
- **Widening once.** The candidate widens a single pass and stops. Ask whether every letter inside the range now has all its occurrences inside. Let them run `whole-string`.
- **Missing the whole string.** The candidate never considers the entire string as the one good answer. Ask what widening the first letter reaches. Let them run `abcabc`.

## Prerequisites

- Sorting intervals by where they end.
- Recording the first and last position of each letter in one pass.
- Choosing from a sorted list of candidates while keeping a table of the best result so far.
