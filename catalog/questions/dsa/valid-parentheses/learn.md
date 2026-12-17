## Pattern

A stack: match each closing bracket with the newest opening bracket that is still open, in one pass from left to right.

## Key insight

A closing bracket can only close the newest open bracket. Closing an older one would leave the newer one open inside a finished pair. So keep the open brackets in a pile and look only at its top.

## Questions that lead there

1. Show `question`. Which bracket does each closing bracket belong to here?
2. Which pairs could you tick off at once, without looking at the rest? Show `remove-pairs`, then step through it.
3. After the first pass, why does a round pair become neighbours? What does the bracket left at the end tell you?
4. How many passes could a string of 10,000 brackets need, if each pair sits inside the next?
5. Now read only once. A closing bracket arrives: which of the brackets still open can it close?
6. What goes wrong if it closes an older one? Show `wrong-top`, then step through it.
7. So which open bracket do you need to see at each moment, and what should be there once it is paired? Show `pile`, then step through it.
8. What if a closing bracket arrives and nothing is open? Show `empty-pile`, then step through it.
9. The string is over and no step failed. Are you done? Show `left-open`, then step through it.

## Traps

- **Only counting.** Ask: "Does the order of the brackets matter here?" Let them run `interleaved`.
- **One kind of bracket.** Ask: "Should a square bracket close a round one?" Let them run `mixed-kinds`.
- **Removing pairs once.** Ask: "After you cut a pair, can two other brackets become neighbours?" Let them run `nested-deep`.
- **Looking at the top of an empty pile.** Ask what the code does when the first bracket is a closing one. Let them run `close-first`.
- **Ignoring what is left over.** Ask: "What is still open when the string ends?" Let them run `all-open`.

## Prerequisites

- Strings and one pass over their characters.
- A list you can add to and take from at one end.
