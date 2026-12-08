## Pattern

One pass over a string where some characters move a level up and others move it down.

## Key insight

The number of open pairs at any point is a running count. Opening adds one, closing takes one away. The answer is the highest that count ever gets, because the deepest position is always inside the most recent opening parenthesis.

## Questions that lead there

1. Which characters change how many pairs enclose you, and which do not?
2. If you read `(1)+(2)`, what is the depth after the first pair closes? Is it zero?
3. Does a pair that closes ever stop enclosing the digits that come after it, if it is still inside another pair?
4. So what single number can you track while reading, and when should you write it down?

## Traps

- **Counting every opening parenthesis.** Ask how deep the digit in `(1)+(2)+(3)` is. Let them run `sibling-pairs`.
- **Resetting the level on a closing parenthesis.** Ask how many pairs still enclose the digit after a pair closes inside another. Let them run `close-then-deeper`.
- **Forgetting the no-parentheses case.** A string with no parentheses has depth 0. Let them run `no-parens`.

## Prerequisites

- Reading a string one character at a time.
- Keeping a running count and a best-so-far value.
