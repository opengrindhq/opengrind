## Pattern

Count the letters a plate needs, then scan the candidates and keep the shortest one that has enough of each letter.

## Key insight

A word completes the plate when it has at least as many copies of each letter as the plate does. Presence is not enough, and a tie in length goes to the first word.

## Questions that lead there

1. Which characters on the plate count as letters?
2. If the plate has two m's, what must a completing word have?
3. How would you check a word against the plate's counts quickly?
4. When two words are the same length, which one does the statement want?
5. What do you need to remember about the best word so far?

## Traps

- **Checking only for presence.** Ask how many m's a word needs when the plate has two. Let them run `repeated-letter-trap`.
- **Taking the last of the tied words.** Ask which of two equal-length words comes first in the list. Let them run `tie-first-wins`.

## Prerequisites

- Strings and one pass over a list.
- Counting characters with an array of 26 slots or a dictionary.
