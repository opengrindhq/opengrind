## Pattern

Matching two strings in one pass, where a wildcard can stand for a varying amount of text.

## Key insight

Only the latest star needs to be reconsidered. Once a later star has matched, it can absorb anything an earlier star would have given up, so letting the latest star take one more character covers every case.

## Questions that lead there

1. Match `a?c` against `abc` by hand. What does the question mark do?
2. For `a*c` against `abbbc`, how many characters does the star take, and how do you find that out while reading?
3. When a letter fails to match after a star, which star could be given another character?
4. Can an earlier star ever need to change once a later star exists?
5. What is left to check after the text runs out?

## Traps

- **Stars that cannot give back.** Ask: "What if the star has to stop earlier?" Let them run `greedy-star-trap`.
- **Stars at the end.** Ask: "Can a star match nothing, even at the end?" Let them run `trailing-star-trap`.
- **Empty text.** Ask what a pattern of stars should give for an empty text. Let them run `empty-text-stars`.
- **A star and a late failure.** Ask: "The text ends in b and the pattern ends in a. Can the star fix that?" Let them run `late-mismatch`.
- **Leftover pattern.** Ask: "When the text runs out, is the pattern necessarily finished?" Let them run `single-mismatch`.

## Prerequisites

- Walking two strings with indices.
- Trying an alternative and undoing it.
