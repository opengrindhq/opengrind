## Pattern

Greedy line filling, then one division to share out the spare spaces. The work is in getting the three kinds of line right.

## Key insight

Once a line's words are chosen, its number of spaces is fixed. Divide them by the gaps: every gap gets the even share, and the left gaps get one more each until the remainder is used up. A line with one word, and the last line, are padded at the right end.

## Questions that lead there

1. Show `question`. Look at the tinted boxes. What is different about the spaces in the first line and in the other two?
2. Before any stretching, how long is a line with `I` and `go` on it?
3. How do you decide whether the next word joins the line? Show `pack`, then step through it.
4. When a word doesn't fit, where does it go?
5. The first line has 7 letters, 12 places and 3 gaps. How many spaces are there to share, and how many does each gap get?
6. Some are left over. Which gaps get them, and how many each? Show `spread`, then step through it.
7. `school` is alone on its line. How many gaps does it have, and what would the division do?
8. Which other line follows a different rule? Show `lines`, then step through it.
9. How does the code know it is on the last line?

## Traps

- **Stretching the last line.** Ask: "Does the statement treat the last line like the others?" Let them run `last-line-trap`.
- **Giving the leftover to the right.** Ask: "Which gaps get the extra space?" Let them run `odd-spaces-trap`.
- **Putting the whole leftover in one gap.** Ask: "If two spaces are left over, can both go in the same gap?" Let them run `two-extra-spaces`.
- **Dividing by zero gaps.** Ask: "How many gaps does a line with one word have?" Let them run `long-words-alone`.
- **Forgetting the space when testing a word.** Ask: "What else goes on the line besides the word's letters?" Let them run `two-short-words`.

## Prerequisites

- Building a string piece by piece.
- Integer division and its remainder.
