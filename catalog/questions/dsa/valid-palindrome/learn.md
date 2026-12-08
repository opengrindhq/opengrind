## Pattern

Checking a sequence from both ends, where each step either skips a character or confirms a matching pair.

## Key insight

Each character that counts is only ever compared with its mirror. Skipping a character that does not count costs nothing, so the cleaned text never has to be built.

## Questions that lead there

1. Write the cleanup out in full. How much extra memory does the copy take for 200,000 characters?
2. What does a comma or a space do to the palindrome check, if you keep it?
3. Which characters of the original string must you compare with each other?
4. If the first character is punctuation, what can you do with it?
5. Once a pair matches, what is left to check?

## Traps

- **Keeping punctuation.** Ask whether a space changes whether a phrase reads the same both ways. Let them run `commas-and-caps`.
- **Dropping digits.** Ask what a digit does to a palindrome. Let them run `digit-not-letter`.
- **Case.** Ask whether capitals should count. Let them run `doubled-caps`.

## Prerequisites

- Indexing into a string and walking it from both ends.
- Character classes: letters, digits and case.
