## Pattern

Take the tokens one at a time, and check each one in a single scan that stops at the first broken rule.

## Key insight

A rule always breaks at one character, and its place, its neighbours or a small count show it. So one scan finds any broken rule, and a scan that reaches the end proves the token valid.

## Questions that lead there

1. Show `question`. How many tokens are there? What do the empty boxes do?
2. How would you check one token if you took the rules one at a time? How often would you read each character?
3. Which rule can you check from one character alone? Which need its place or its neighbours?
4. The first character of `4k-tv,` is a digit. Do you need to read the rest? Why not?
5. Show `scan`, then step through it. Where does each scan stop, and what stops it?
6. What do you know about a token when its scan reaches the end?
7. Is `!` alone a valid word? Which rule could it break? Show `hyphens-and-marks`, then step through it.
8. Why must both counts start again at zero for each token?
9. What goes wrong if you count the marks but forget where they sit? Show `mark-anywhere`, then step through it.
10. How many times is each character read? What is kept besides the sentence?

## Traps

- **A mark in the middle.** Ask where the mark must be. Let them run `mark-in-middle`.
- **A hyphen at the edge.** Ask what has to be on each side of the hyphen. Let them run `hyphen-at-end`, then `hyphen-at-start`.
- **A hyphen next to a mark.** Ask whether any neighbour will do. Let them run `hyphen-then-mark`.
- **Two hyphens.** Ask what rejects a token whose two hyphens both have letters on both sides. Let them run `two-hyphens`.
- **A lone mark.** Ask whether a valid word needs a letter. Let them run `lone-mark`.
- **Wide gaps.** Ask what lies between two spaces in a row, and whether it is a token. Let them run `double-gap`.

## Prerequisites

- Cutting a string into pieces at a separator.
- Looping over the characters of a string by position.
