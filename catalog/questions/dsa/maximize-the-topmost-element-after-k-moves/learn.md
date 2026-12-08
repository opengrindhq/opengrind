## Pattern

Work out which numbers can end on top, then compare only a few candidates.

## Key insight

The top after the last move is either the number that is now uncovered by the removals, or a number put back on the last move. Putting back the largest of the numbers taken off before that move is always at least as good as any other choice. Once you have more moves than numbers, you can clear the pile and restore the biggest value.

## Questions that lead there

1. If you only take numbers off, which number is on top after k moves?
2. If the last move puts a number back, which numbers could it be?
3. Which numbers are taken off before the last move, when you take off k minus one in total?
4. When you have more moves than numbers, what can you do with the leftover moves?
5. What does a pile of one number do with an odd number of moves?

## Traps

- **Restoring from the wrong range.** Ask: "How many numbers are taken off before the final restore?" Let them run `last-removed`.
- **Forgetting that taking off k numbers is an option.** Ask what is on top when you only remove. Let them run `one-move`.
- **Treating a one-number pile like any other.** Ask what the pile looks like after each move. Let them run `lone-odd`.

## Prerequisites

- Reading a list from the front and taking a maximum over part of it.
- Checking small cases by hand before writing a general rule.
