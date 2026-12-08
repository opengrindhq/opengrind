## Pattern

Build every valid answer one character at a time, and cut off the branches that can never become valid.

## Key insight

Two counts are enough. An opening parenthesis is allowed while spares remain. A closing one is allowed only when it has an opening partner still waiting. Every string built under those two rules is valid, so nothing needs checking at the end.

## Questions that lead there

1. Can a string begin with a closing parenthesis? Why not?
2. What does the number of opening characters so far tell you about what may come next?
3. When is a closing character safe to add?
4. What do you need to undo after you have tried one choice and come back?
5. How many answers are there for n pairs, and how does that set the cost?

## Traps

- **Repeats from inserting pairs.** Ask whether two different insert positions can give the same string. Let them run `two-pairs`.
- **The smallest case.** Ask what the answer is for a single pair, and whether there is only one. Let them run `one-pair`.
- **Letting a closing parenthesis come early.** Ask whether a string may begin with a closing character. Let them run `three-pairs`.
- **Building from smaller answers by wrapping or adding one pair.** Ask whether two blocks of two pairs, side by side, can be produced. Let them run `six-pairs`.

## Prerequisites

- Recursion, and how a call returns to its caller.
- Strings and how they are built.
- Counting with two numbers at once.
