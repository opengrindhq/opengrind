## Pattern

Work done once before the queries. Link each position back to the last earlier copy of its value, then ask for the largest link in a range. A sparse table answers that from two stored blocks.

## Key insight

A range has a repeat exactly when some link in it leads to the range's start or later. So one number decides each query: the largest link in the range.

## Questions that lead there

1. Show `question`. What does one query ask, and are both ends of the range part of it?
2. How would you answer the queries with no cleverness at all? Show `scan`, then step through it.
3. Look down one column of the finished picture. What work was repeated?
4. The array never changes. What could you store about each position, before any query, that helps you spot a repeat?
5. Show `links`, then step through it. Why does the note for a value move up each time the value is seen?
6. You have a range and the links inside it. When does a link prove a repeat, and when does it prove nothing?
7. Do you need to look at every link in the range, or is one enough? Show `inside`, then step through it.
8. In the last two queries, what changed when the range lost its first position?
9. How do you get the largest link of a range without reading it all? Show `build`, then step through it.
10. A range has some length. Which stored length do you pick, and where does each of the two blocks start? Show `lookup`, then step through it.
11. Can a position before the range ever have a link into it? What does that let you store in place of the grid?

## Traps

- **Linking to the first copy, not the nearest.** The map must be updated at every position. With three equal values in a row, the third would link past the second. Let them run `zeros`.
- **Treating a link to the start as outside.** A link equal to the start leads to the first position of the range, so it is a repeat. Let them run `example-4` and look at its third query.
- **Comparing the largest link with the right end.** A link always leads backward, so it is always less than the right end, and every answer comes out true. Let them run `example-1`.
- **Starting the second block one index early.** It must end at the right end, so its start is the right end minus the length, plus one. Let them run `gap-duplicate`.
- **Comparing neighbours only.** Equal values can have others between them. Let them run `gap-duplicate`.

## Prerequisites

- A hash map from a value to an index.
- Powers of two, and finding the largest one that is at most a given number.
- Filling a grid line by line from the line before.
