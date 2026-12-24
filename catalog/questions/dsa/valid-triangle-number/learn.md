## Pattern

Sort, fix the longest side, then close in with two pointers from opposite ends.

## Key insight

With the longest side fixed, add the smallest and the largest of the shorter lengths. If they reach past it, every length between them does too with the larger one, so one sum counts the whole run. If they don't, the smallest has already failed with its best partner, so it can go.

## Questions that lead there

1. Show `question`. When do three lengths make a triangle, and what happens when the sum only matches the longest?
2. How would you count them with no cleverness at all? Show `every-triple`, then step through it.
3. How many cells does one sum settle? How many triples do 1,000 lengths have?
4. You had to find the longest of the three each time. What would save you that?
5. Put the lengths in order and take one pair. Which later lengths close with it, and where do they stop? Show `one-pair`, then step through it.
6. Now fix the longest side instead. Take the smallest length and the largest one before it. If their sum reaches past, what about every length between them?
7. And if the sum doesn't reach, can the smallest length work with any other partner?
8. So what does each sum let you do? Show `close-in`, then step through it.
9. How many sums does one longest side take at most?

## Traps

- **Counting a sum that only matches.** Ask what shape 2, 2 and 4 make. Let them run `trap-equal-sum`.
- **Checking only neighbours in the sorted list.** Ask whether 3, 8 and 9 make a triangle. Let them run `trap-consecutive`.
- **Moving the wrong end after a hit.** Moving the left end counts some pairs again. Ask which length has met every partner it has left. Let them run `trap-consecutive`.
- **Counting one too many in a run.** The right end is not its own partner, so the run has j - i pairs, not j - i + 1. Let them run `ceiling-lengths`.
- **Removing repeated lengths.** Positions decide, so equal lengths at different positions all count. Let them run `zero-and-ties`.

## Prerequisites

- Sorting, and reading a sorted list from both ends.
- Binary search for the first item that is large enough, for the second approach.
