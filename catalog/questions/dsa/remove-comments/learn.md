## Pattern

A state machine: read the text once from left to right, and let one remembered fact, inside a block or not, decide what the next characters mean.

## Key insight

A block comment can hide a line break. So the flag and the line being built must both survive from one source line to the next. An output line is finished only when a source line ends outside every block.

## Questions that lead there

1. Show `question`. Which characters stay, and why do the a and the c end up in one line?
2. How would you clean a single line with no block left open? Show `each-line-alone`, then step through it.
3. In that run, the c in line 1 was lost. What did the code not know when it started line 1?
4. So what has to be remembered at the end of a source line? There are two things.
5. Inside a block, which characters can change anything? What about a double slash?
6. Outside a block, what are the three cases for the next two characters? Show `scan`, then step through it.
7. After the b, line 0 ends. Why is nothing added to the answer yet?
8. Inside a block, why skip one character at a time and not two?
9. When is an output line finished? Is a line of spaces the same as an empty line?

## Traps

- **Clearing the line being built at every line break.** Ask: "What happens to the text before a block that closes on a later line?" Let them run `blank-lines-in-block`.
- **Overlapping markers.** Ask: "Can the star that opens a block also help to close it?" Let them run `slash-star-slash`.
- **Double slash inside a block.** Ask: "Does a line comment start if we are already inside a block?" Let them run `slashes-in-block`.
- **Lines of spaces.** Ask: "Is a line that holds only spaces empty?" Let them run `spaces-kept`.

## Prerequisites

- Indexing into strings and reading two characters at a time.
- A loop that sometimes moves on by one and sometimes by two.
