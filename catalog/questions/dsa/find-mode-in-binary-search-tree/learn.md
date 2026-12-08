## Pattern

Walk a sorted sequence once and count runs of equal items as you go.

## Key insight

A binary search tree read in order gives its values in sorted order, so equal values sit side by side. The question then becomes counting runs, and you only need the current run and the best run so far.

## Questions that lead there

1. How would you find the most common number in a plain list?
2. Where can a repeated value sit in a binary search tree, compared with its parent?
3. If the values came out sorted, where would the copies of one value be?
4. How many numbers do you need to remember as you pass through a sorted sequence?
5. What happens to your current run when the value changes?
6. What do you do when a run ties the best run, rather than beats it?

## Traps

- **Only one answer.** Ask: "What if two values both appear twice?" Let them run `tie-two-ways`.
- **Runs that carry over.** Ask what the run length should be when the value changes. Let them run `stale-run-count`.

## Prerequisites

- Binary search tree rules: the left side holds smaller or equal values, the right side larger or equal.
- Walking a tree without recursion, using a stack, for the in-order walk.
- Counting with a map, for the first approach.
