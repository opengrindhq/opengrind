## Pattern

Compare a short string with the start of each item in a list, and count the matches.

## Key insight

Only the first letters of a word can make it match. Line the prefix up with the start of the word, and compare exactly as many letters as the prefix has.

## Questions that lead there

1. Where in a word does the prefix have to appear for the word to count?
2. How many letters of each word do you need to look at?
3. What happens when a word is shorter than the prefix?
4. If a word equals the prefix exactly, does it count? Why?
5. Could a check that looks only at the first letter ever give the right answer? When would it fail?

## Traps

- **Searching anywhere in the word.** Ask: "Does a match in the middle of the word start with the prefix?" Let them run `inside-trap`.
- **Matching only the first letter.** Ask how many letters the prefix has. Let them run `first-letter-trap`.
- **Reading past a short word.** Ask what the slice gives when the word is shorter than the prefix. Let them run `shorter-than-prefix`.

## Prerequisites

- Slicing or indexing strings.
- Counting matches while looping over a list.
