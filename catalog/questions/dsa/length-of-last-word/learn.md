## Pattern

A scan from the end of the string: skip the spaces, then count letters until the word is over.

## Key insight

The final word is the one nearest the right end. Reading from there finds its last letter first, then the place before its first letter. The other words are never read.

## Questions that lead there

1. Show `question`. Which characters count towards the answer, and which don't?
2. Say you split the string at every space. What is the last piece when the string ends in spaces?
3. Suppose the split drops the empty pieces. How much of the string does it copy, and how much of that do you need?
4. Which end of the string is the final word nearest to? What might stand between it and that end?
5. Reading from the right, how do you know you are on the last letter of the final word?
6. Show `scan`, then step through it until `end` stops. Why must `end` stay there while `start` moves on?
7. Step through the rest. How do you know the word is over? Why is the length `end - start`, with nothing added?
8. What if no space stands before the word? Show `only-word`, then step through it. What must the loop check before it reads a character?

## Traps

- **Measuring the piece after the last space.** Ask: "The string ends in three spaces. What is after the last one?" Let them run `trailing-spaces`.
- **Taking the longest word.** Ask: "Is the final word always the longest?" Let them run `longest-not-last`.
- **Stopping at position 0.** Ask: "If the loop stops on the first letter, is that letter counted?" Let them run `word-at-start`.

## Prerequisites

- Reading a character of a string by its position.
- A loop that moves backwards and stops at the start.
