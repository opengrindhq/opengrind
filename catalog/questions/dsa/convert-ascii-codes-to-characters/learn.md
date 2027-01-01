## Pattern

Turn each item of a list into one piece, keep the pieces in order, and join them once at the end.

## Key insight

Each code stands for exactly one character, and no later code changes it. So each character can be put aside once and never copied until the final join.

## Questions that lead there

1. Show `question`. What does each number stand for, and what do we return?
2. How does your language turn the number 72 into `H`?
3. You have one character for each code. What is the simplest way to build the text? Show `longer-text`, then step through it.
4. Stop at the code 32. What is added to the text there?
5. What do the grey boxes in the grid count? How do they grow with each pass?
6. How many characters would that write for 100,000 codes?
7. Does any character change after it is written? So do we need a complete text after every pass?
8. What could we keep instead? Show `one-pass`, then step through it.
9. How do you know that the order is right and nothing is missing?

## Traps

- **Adding the number, not its character.** Ask: "What does your text hold after the first code?" Let them run `example-1` and read what comes out.
- **Removing spaces from the ends.** Ask: "Is that space part of the answer?" Let them run `single-space`.
- **Adding each character to the front.** Let them run `example-1`: it comes out as `iH`.
- **Adding the code of `A` to each number.** Ask: "Is 72 a position in the alphabet, or already a full code?" Let them run `example-1`.

## Prerequisites

- Looping over a list.
- Joining characters into a string.
