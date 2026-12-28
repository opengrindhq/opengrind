## Pattern

Keep the covered numbers as a few pieces, in order and sharing no number, so binary search finds the ones a new interval changes.

## Key insight

When no two stored pieces share a number, the count is the sum of their lengths. A new interval changes only the pieces it shares numbers with, and they sit next to each other. So the total can be fixed at every add.

## Questions that lead there

1. Show `question`. Which numbers sit in more than one row? How many are covered in all?
2. What goes wrong if you just add up the lengths?
3. One interval can hold a billion numbers. What could you store in place of them?
4. Take the stored intervals in order of start. When does the next one join the run you are growing, and when is that run finished? Show `merge-each-count`, then step through the first count.
5. An interval lies inside the run. Where should the run end now? Step on through the second count.
6. What did the second count reuse from the first? What would that cost with thousands of counts?
7. Suppose you keep the finished runs as pieces. A new interval arrives. Which pieces can stay as they are?
8. The starts are sorted. What about the ends? Which list tells you the first piece that changes, and which tells you where to stop?
9. Several pieces join into one. How many numbers are new? Show `absorb-the-touched`, then step through it. At each add, ask for the new total before reading it.
10. A piece ends at 10 and the next starts at 11. Do they have to join?

## Traps

- **Adding up the lengths.** Ask how many new numbers an interval adds when it lies inside an old one. Let them run `inside-one`.
- **Not subtracting what the old pieces held.** Ask what happens to the total when the same interval arrives again. Let them run `repeated-interval`.
- **Missing a piece that starts before the new interval and reaches into it.** Ask whether that piece shares numbers with it. Let them run `chain-overlaps`.
- **Storing the new interval's own ends for the joined piece.** Ask what happens to an old piece that sticks out on one side. Let them run `example-1`.
- **Storing every covered number.** Ask how many entries one add can make. Let them run `whole-range`.

## Prerequisites

- Merging a sorted list of intervals.
- Binary search for the first value that is at least, or more than, a target.
