## Pattern

A single left-to-right pass that swaps one kind of character for a fixed piece of text.

## Key insight

Each space's replacement depends only on that space. So no character needs to be looked at twice, and nothing has to be undone once it is written.

## Questions that lead there

1. What does one space turn into? What about every other character?
2. If you go left to right, does a later character ever change an earlier one?
3. Is the answer the same length as the input?
4. Where would you put each piece as you find it?
5. Once every character has a piece, what is left to do?

## Traps

- **Stopping at the first space.** Ask what happens to the spaces after the first one. Let them run `three-words`.
- **Splitting on whitespace.** Ask how many pieces a space at the very start should give. Let them run `leading-spaces`.
- **Forgetting repeated spaces.** Ask how many pieces two spaces in a row should make. Let them run `double-space`.

## Prerequisites

- Strings and walking through them one character at a time.
- Building a result from pieces, rather than editing text in place.
