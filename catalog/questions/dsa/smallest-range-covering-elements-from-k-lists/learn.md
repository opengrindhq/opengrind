## Pattern

A k-way merge: keep one current number from each sorted list, and always move the list that holds the smallest.

## Key insight

Start at the first number of every list, and the top is as low as it can be. Only raising the bottom can narrow the range. The bottom is the smallest current number, so only that list has to move.

## Questions that lead there

1. Show `question`. Can you find a range that holds a number from every list? What makes it narrow?
2. Suppose the range starts at 4. Which number would you take from each list, and why not a later one?
3. Could the best range start at a value that is in no list?
4. Show `every-bottom` at its start, then step through it. What decides the top each time?
5. Step to the bottom of 7. Why does no range from here work?
6. Go back to the bottoms 1 and 2. Which picks changed? What were the other searches for?
7. Show `move-smallest` at its start. Can the top go any lower? So which end has to move?
8. Ask before stepping: "What if we move list 2 instead?" The bottom stays at 1, so the range can't get narrower.
9. Step through it. Why is it safe to cross out the smallest number for good?
10. With 3500 lists, how do you find the smallest current number quickly? Look at the row under the grid.
11. Look at the last step. List 0 and list 2 are not the ones that ran out. Why can we stop?

## Traps

- **Trying bottoms from the first list only.** Ask which list holds the bottom of the best range. Let them run `start-in-middle`.
- **Letting a later range win a tie.** Ask which range the statement prefers when widths match. Let them run `tied-widths`.
- **Moving past the end of a list.** Ask what a list with no next number means for every later range. Let them run `two-singletons`.
- **Forgetting to raise the top.** Ask what happens to the top when a list moves on to a number above it. Let them run `example-1`.

## Prerequisites

- Binary search for the first number at or above a value.
- Min-heaps: put a value in, take the smallest out.
- Merging sorted lists.
