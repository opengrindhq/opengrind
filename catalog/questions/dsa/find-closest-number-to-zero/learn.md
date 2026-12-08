## Pattern

One pass that keeps the best value so far, where the comparison uses a measure that is not the value itself.

## Key insight

Compare numbers by how far they sit from zero, not by their signed values. Then break ties by taking the larger number. One stored value and one pass are enough.

## Questions that lead there

1. Which number in `[-9, 4, 6]` is nearest zero? How do you know?
2. If the list were `[-4, 4]`, which of the two would you pick, and why?
3. How would you measure how far a negative number sits from zero?
4. Do you need to look at the whole list before you can name the best, or can you update as you go?
5. What should the best be at the start, before any number has been read?
6. When two numbers are equally near, what rule decides between them?

## Traps

- **Smaller on a tie.** Ask which number of a tied pair the statement wants. Let them run `pair-plus-minus`.
- **Keeping the first tied number.** Ask what happens when a larger tied number comes later. Let them run `tie-prefers-larger`.

## Prerequisites

- Looping over a list and keeping a running best.
- Comparing numbers by a measure you compute from them.
