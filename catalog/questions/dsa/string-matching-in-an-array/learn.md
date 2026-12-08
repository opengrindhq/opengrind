## Pattern

Compare every word with every other word, using a substring test on each pair.

## Key insight

A word is a match when it sits anywhere inside a different word. Its position does not matter, and neither does the position of the host word in the list.

## Questions that lead there

1. Take one word. What must another word look like for this word to count as a match?
2. Does the match have to be at the start of the host word?
3. What happens if the host word comes before the guest in the list?
4. Why must a word be skipped when it is compared with itself?

## Traps

- **Only the beginnings.** Ask whether "art" is inside "start". Let them run `middle-match`.
- **Only the words after it.** Ask what happens when the host word is listed first. Let them run `shrinking-chain`.

## Prerequisites

- Looping over an array of strings, with nested loops.
- Substring search in the language you use.
