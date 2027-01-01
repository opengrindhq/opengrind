## Pattern

One pass over the string, remembering where each letter was first seen and looking it up when the letter comes back.

## Key insight

At a letter's second copy, the only thing you need from the past is where its first copy was. The letters between are the difference of the two positions, minus one.

## Questions that lead there

1. Show `question`. Take the letter q. How many letters lie strictly between its two copies, and how many does `distance` ask for?
2. How would you check every letter with no cleverness at all? Show `scan-each`, then step through it.
3. Some scans reach the end and find nothing. Which copies did they start from?
4. Now stand on the second q, at position 4. What one fact about the first q would save you from reading anything again?
5. The copies of q are at 1 and 4. Why is the count 2 and not 3?
6. Where could you keep that fact for each letter, and what would say "not seen yet"?
7. Show `remember-first`, then step through it. What does a first copy do, and what does a second copy do?
8. What should happen at the first count that doesn't match? Show `first-miss`, then step through it.
9. Why do the entries for letters that aren't in the string never matter here?

## Traps

- **Forgetting to take off one.** Ask: "If the two copies touch, how many letters lie between them?" Let them run `adjacent-pair-zero`.
- **Checking all 26 letters.** Ask: "What does your code do with a letter that never appears?" Let them run `unused-letters-ignored`.
- **Checking only one letter.** Ask: "One pair matched. Is that enough to return true?" Let them run `crossed-pairs-no`.

## Prerequisites

- Lists and a single pass over a string.
- Turning a lowercase letter into an index from 0 to 25.
