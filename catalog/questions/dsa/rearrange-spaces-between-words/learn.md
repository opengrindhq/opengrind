## Pattern

Count a total, then rebuild a string from it with a fixed layout.

## Key insight

Every gap gets the same number of spaces, so the layout depends only on the total spaces and the number of words. Divide the total by the number of gaps, and whatever doesn't divide goes at the end.

## Questions that lead there

1. How many spaces are there in the whole line, and how many words?
2. How many gaps are there between the words? Is it the number of words, or one fewer?
3. If the spaces don't divide exactly by the number of gaps, what is left over?
4. Where does the problem say the leftover spaces should go?
5. What happens when there is only one word? Does a gap exist?

## Traps

- **Leftover spaces in front, or dropped.** Ask: "Where do the spaces that don't divide evenly go, and how long must the answer be?" Let them run `uneven-split`.
- **One word.** Ask what the formula divides by when there are no gaps. Let them run `lone-word-padded`.
- **Long runs of spaces.** Ask whether the spaces should be counted before or after splitting the words. Let them run `wide-gap`.

## Prerequisites

- Splitting and joining strings.
- Integer division and remainders.
