## Pattern

Compare each letter with its neighbour and decide, once per letter, whether it stays. The recursion walks the string and hands the rest on.

## Key insight

A letter that matches the letter before it is only a repeat of the same run. Keep the first letter of each run and every other letter goes, so you never have to undo a removal.

## Questions that lead there

1. What is left after you remove the second letter of the pair in `aa`? What about in `aaa`?
2. If you remove one letter, can two other letters become neighbours? Does that matter here?
3. For each letter, what do you need to know to decide whether it stays?
4. If you solve the rest of the string first, what decision is left for the first letter?

## Traps

- **Removing both letters of a pair.** Ask what the task says happens to the first letter of a matching pair. Let them run `pairs-cancel-trap`.
- **Stopping after the first cut.** Ask what is still left once the first repeat is gone. Let them run `one-cut-trap`.

## Prerequisites

- Comparing neighbouring items in a list or string.
- Writing a function that calls itself on a smaller input.
- Building a result from pieces as you go.
