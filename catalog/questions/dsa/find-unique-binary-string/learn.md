## Pattern

Build the answer one position at a time, so that each given string is ruled out by one bit of its own.

## Key insight

Two strings are different as soon as they differ in one position. If bit i of the answer is the opposite of bit i of string i, the answer can't be string i. There is one position for each string, so all of them are ruled out.

## Questions that lead there

1. Show `question`. How many strings of 4 bits exist, and how many are taken?
2. How would you find a free one with no cleverness at all? Show `count-up`, then step through it.
3. How many candidates can be taken before a free one must come? Why can't two candidates use up the same given string?
4. What does this way have to store, and how much work is it?
5. Now build the answer instead of searching. In how many positions must two strings differ to be different?
6. Take string 0, and say only position 0 of the answer may be used for it. Which bit do you write? Show `flip` and take one step.
7. Which position is still empty for string 1? Does writing it undo what we did for string 0? Step through the rest.
8. At the end, someone claims the answer equals string 2. Which position proves them wrong?

## Traps

- **Copying the bits without flipping them.** Ask: "Your answer agrees with string i at position i. What stops it from being that string?" Let them run `two-diagonal-hit`.
- **Always returning zeros.** Ask what happens when the list already holds that string. Let them run `three-zero-present`.
- **Flipping the first bit of every string.** Ask which position tells the answer apart from string 1. Let them run `three-mixed`.

## Prerequisites

- Reading one character of a string by its position.
- Writing a small number in binary.
- Sets, for checking whether a string is taken.
