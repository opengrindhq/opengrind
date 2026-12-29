## Pattern

A sweep over queries sorted by right end, with the last index of each value. Knowing every query up front, and so being free to reorder them, is often called answering them offline.

## Key insight

There are only 100 possible values, so a query can afford to check each one. Once the list is read up to a window's right end, a value is inside exactly when its last index is at or after the left end.

## Questions that lead there

1. Show `question`. In the window from 0 to 4, which two different values are closest? Where do they stand in the list?
2. What could you do to a window's values so that the closest two are always neighbours? Why does that work?
3. Show `each-window`, then step through it. Which entries are read more than once?
4. How many reads is that for 100,000 entries and 20,000 queries?
5. Look at the limits. How many different values can a window hold? What would you need to know about each one?
6. Say you have read the list up to a window's right end, and a value has come up twice. Which copy tells you whether the value is inside? Show `last-copy`, then step through it.
7. Which number do you compare with the left end, and how?
8. What goes wrong if you have already read past the window's right end? What order of the queries avoids it?
9. Show `sweep`, then step through it. Why is 7 outside the window from 1 to 3, and what brings it back?
10. The windows were answered in a new order. How does each answer get back to its own place?

## Traps

- **Comparing neighbours in the list's own order.** The closest two values can be far apart in the list. Let them run `unsorted-trap`.
- **Counting two equal entries as a gap of 0.** The question asks for two different values. Ask what a window of equal entries should give. Let them run `same-run`.
- **Keeping the first index of a value.** An early copy can lie before the window while a later one is inside it. Let them run `example-1`.
- **Taking the queries as they came.** After a window that ends late, the last indexes belong to entries past an earlier window. Let them run `example-4`.
- **Returning the answers in sorted order.** Ask what order the caller expects. Let them run `hidden-gap`.
- **Starting every last index at 0.** Values never read then look as if they stand at index 0. Let them run `example-2`.

## Prerequisites

- Sorting, and sorting positions by the value they point to.
- An array indexed by value, when the values are small.
- A position that only moves forward over a list.
