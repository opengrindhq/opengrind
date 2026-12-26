## Pattern

List every run of neighbouring items with two nested loops, one over the start and one over the end.

## Key insight

A substring is set by its start and its end, the position just after its last letter. So every pair of a start and a later end gives one substring, and the two loops visit each pair once. The answer itself is that long, so nothing can be saved.

## Questions that lead there

1. Show `question`. Write down every substring of `xyx`. How do you know none is missing?
2. Which two numbers set one substring? What are they for `xy`?
3. Show `every-pair` at its start. What does each blank cell stand for, and why are some cells dots?
4. Step through the first row. What stays the same, and what moves?
5. The first row is full. Which substrings are now surely in the list?
6. At the last step, `x` is already in the list. Why do we add it again?
7. Every cell is filled. Why does that mean nothing is missing and no place is listed twice?
8. Show `lost-in-a-set` and step through it. Which cells does the set drop, and why does the task want them?
9. How many cells does a string of `n` letters have? What does copying all those letters cost?

## Traps

- **Dropping equal texts.** Ask how many times "a" belongs in the answer for "aaa". Let them run `all-same-letter`.
- **Stopping the end too early.** Ask which end gives a substring that includes the last letter. Let them run `two-letters`.
- **Letting the end begin at the start.** Ask what text sits between a start and an equal end. Let them run `one-letter`.
- **Passing the end where a length is wanted.** In C++, ask what the second number given to substr means. Let them run `example-1`.

## Prerequisites

- Positions in a string, counted from 0.
- A loop inside another loop.
- Copying the part of a string between two positions.
