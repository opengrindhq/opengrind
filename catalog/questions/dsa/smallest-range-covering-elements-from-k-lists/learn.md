## Pattern

Walk all the lists together, always moving the one that holds the smallest current number.

## Key insight

A range's width is its top minus its bottom. To make the range narrower, you have to raise the bottom, which means moving past the smallest current number. Only that list needs to move. Keep the largest current number as the top, and the range is always the smallest current number to the largest.

## Questions that lead there

1. Each list offers a choice. Which number could be the bottom of the best range?
2. If you move a pointer that is not on the smallest number, does the bottom change?
3. Which list should you move to raise the bottom, and what happens when that list runs out?
4. How would you find the smallest of k current numbers without checking all k each time?
5. When is it safe to stop?
6. Two ranges have the same width. Which one should you keep?

## Traps

- **Only trying the first list.** Ask which list holds the bottom of the best range. Let them run `start-in-middle`.
- **Breaking ties by taking the later range.** Ask which range the statement prefers when widths match. Let them run `tied-widths`.
- **Running past the end of a list.** Ask what should happen when a list has no more numbers. Let them run `two-singletons`.

## Prerequisites

- Merging sorted lists, and what a heap of current heads gives you.
- Sliding a window over sorted data: moving the start forward to narrow it.
- Thinking about tie-breaking rules explicitly.
