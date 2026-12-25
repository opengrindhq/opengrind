## Pattern

Find one position by reading from the left, then reverse the part before it with two pointers that move toward each other.

## Key insight

The first match alone decides which letters move: everything up to it, with the match included. In that front part, the two outer letters need each other's places, so one swap finishes both.

## Questions that lead there

1. Show `question`. Which letters moved, and which stayed where they were?
2. The word holds two of the same letter. Which one decided where the blue part ends?
3. How would you find that place for a longer word? Show `find-end`, then step through it.
4. At the third step no match has turned up yet. What do we already know about the letters read so far, if one does come later?
5. Why can the walk stop at the first match?
6. What if the walk reaches the last letter with no match? Show `no-match`, then step through it.
7. Now take only the front part. Where does its first letter belong? Which letter is there now?
8. So what single action finishes both letters? Show `swap-front`, then step through it.
9. When is the front finished? Try a front of five letters, then one of four.
10. How many times is each letter read, and how many times can it be swapped? What does that say about the time?

## Traps

- **Using the last occurrence.** Ask which match the rule names. Let them run `repeated-letter`.
- **Leaving the letter out.** Ask whether the letter itself moves when the front reverses. Let them run `two-letter-end`.
- **Reversing a word with no match.** Some versions let the end fall on the last letter when the walk runs out. Let them run `missing-letter`.
- **Swapping too long.** Ask what happens to a pair that is swapped twice. Let them run `stone-e`.

## Prerequisites

- Strings and lists, and reading a letter by its position.
- Swapping two values.
