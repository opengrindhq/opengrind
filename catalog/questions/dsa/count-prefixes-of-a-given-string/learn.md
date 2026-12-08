## Pattern

Compare each item against the same-length piece at one fixed end of a string.

## Key insight

A word is a prefix only if it lines up with the first characters of `s`. The check is one comparison per word, and it never has to look past the front of `s`.

## Questions that lead there

1. What does a prefix have to share with the string it sits in?
2. Where in `s` does a prefix have to sit?
3. If a word is longer than `s`, what can you say about it?
4. What does the statement say about a word that appears twice?
5. So what is one comparison per word enough for?

## Traps

- **Searching anywhere in s.** Ask: "Does the word have to sit at the front?" Let them run `substring-trap`.
- **Counting each distinct word once.** Ask what the statement says about repeats. Let them run `repeat-trap`.
- **Matching a longer word.** Ask what happens when the word has more characters than s. Let them run `longer-than-s`.

## Prerequisites

- Strings as sequences of characters.
- Comparing a slice of a string with another string.
