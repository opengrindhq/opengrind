## Pattern

Text read from one end, skipping separators until the target piece appears, then counting how far it runs.

## Key insight

The final word is the last run of letters. Reading from the back finds its end first, and then its start, without needing to know the other words.

## Questions that lead there

1. Where in the line does the final word end, even if the line ends in spaces?
2. What separates the final word from the word before it?
3. How do you know when you have passed the start of the final word?
4. If you split the line, what does the last piece look like when the line ends in spaces?
5. Is the last word always the longest one?

## Traps

- **Trailing spaces.** Ask what the last piece is after splitting on single spaces. Let them run `trailing-spaces`.
- **Longest word.** Ask whether the last word is always the longest. Let them run `longest-not-last`.
- **Running past the start.** Ask what the scan does when the only word starts at the first character. Let them run `one-letter`.

## Prerequisites

- Strings as sequences of characters and their indices.
- Reading a loop that moves backwards and stops at a boundary.
