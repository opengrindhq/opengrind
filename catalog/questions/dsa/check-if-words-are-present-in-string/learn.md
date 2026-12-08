## Pattern

Scanning a text for several short words, one at a time, by comparing at each possible starting place.

## Key insight

A word is in the text exactly when one starting place matches all of its letters. Each word can be checked on its own, and one word's answer never affects another's.

## Questions that lead there

1. For a word of length 4 in a text of length 10, how many starting places are there?
2. At one starting place, what has to match before you can say the word is there?
3. What if the word is longer than the text?
4. Does a capital letter in the text match a lowercase letter in the word?
5. Where does the last starting place sit, and does your loop reach it?

## Traps

- **Ignoring case.** Ask whether a capital letter and its lowercase form count as the same letter here. Let them run `case-only`.
- **Searching whole pieces only.** Ask whether a word can sit inside a longer run of letters. Let them run `inside-token`.
- **Stopping one place early.** Ask where the word ends when it starts at the last possible place. Let them run `full-length-word`.

## Prerequisites

- Strings as sequences of characters, and taking slices of them.
- Nested loops over starting places and letters.
