## Pattern

Two indexes into a list of lists, a row and a column, that only move forward.

## Key insight

The pointers never move back, so every empty row is passed once, however many calls come in. Asking whether a value is left means first moving past rows that are finished, and then checking whether a row is still there.

## Questions that lead there

1. What does has_next have to know before it can answer, if the first row is empty?
2. Where is the iterator after next returns the last value of a row?
3. What should happen to the iterator's position when has_next is called and no value is taken?
4. If you may only look at each row once, which indexes do you need to keep?

## Traps

- **Only looking at the current row.** Ask what an empty first row does to the answer. Let them run `edge-empty-first-row`.
- **Counting rows instead of values.** Ask what has_next should say after the last value, when empty rows are still left. Let them run `edge-empty-last-rows`.
- **Taking a value in has_next.** Ask what should change when has_next is called twice in a row. Let them run `trap-repeated-has-next`.

## Prerequisites

- Lists of lists, and indexing into them.
- Keeping state between calls on a class, and what amortized cost means.
