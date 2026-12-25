## Pattern

Simulation with one running value: apply each operation in order and keep only X.

## Key insight

There are four spellings and two effects. An operation that contains a `+` is an increment, and any other is a decrement. The side the letter stands on doesn't matter. So X ends on the number of increments minus the number of decrements.

## Questions that lead there

1. Show `question`. What does X hold after the first operation? After the second?
2. How far can one operation move X?
3. Does `++X` leave X on a different value from `X++` here? Does anything read X in between?
4. There are four spellings. How many different effects are there?
5. What could you look for in an operation to tell its effect, whichever side the letter is on?
6. Show `walk`, then step through it up to the `--X`. What did the `--X` take back?
7. Finish the steps. How do the colours alone give you the answer?
8. Show `below-zero`, then step through it. What happens when X is already 0 and a decrement comes?
9. If you shuffled the operations, could X end on a different value?
10. Show `first-only`, then step through it. What do the red rows have in common?

## Traps

- **Reading only the first character.** Ask what `X++` starts with, then show the picture of the wrong idea and step through it. Let them run `dip-below-zero`.
- **Leaving out the postfix form.** Ask what `X++` does to X when nothing else uses its value. Let them run `postfix-only`.
- **Stopping at zero.** Ask what X holds after a single `--X`. Let them run `one-decrement`.

## Prerequisites

- Checking whether a string contains a character.
- Keeping a running value in a loop.
- Integers below zero.
