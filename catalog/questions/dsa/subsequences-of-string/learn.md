## Pattern

A yes or no choice for every position, explored in order, where each full path gives one answer.

## Key insight

Each position can be kept or dropped, independently of the others. A recursion that tries both options at each position, and undoes the choice on the way back, visits every choice of kept positions exactly once, and the choice that keeps nothing is not recorded.

## Questions that lead there

1. How many choices does one letter give you?
2. If there are n letters, how many combinations of choices exist in total?
3. Once you have decided the first letter, what is left to decide?
4. When every letter has a choice, what is the answer for that path?
5. Why must you undo a choice before trying the other one?

## Traps

- **Dropping repeats.** Ask whether two positions holding the same letter are the same choice. Let them run `double-letter`.
- **Contiguous pieces only.** Ask whether deleting a middle letter is allowed. Let them run `hello-gap`.
- **Forgetting the empty choice.** Ask what the path that keeps nothing should produce. Let them run `single-letter`.

## Prerequisites

- Recursion and how a call stack unwinds.
- Building strings from a list of characters.
