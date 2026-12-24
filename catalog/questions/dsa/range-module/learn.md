## Pattern

Keep the tracked numbers as a few pieces, sorted and never touching, so that binary search finds the ones a call can change.

## Key insight

Only the two ends of each unbroken piece matter. Sorted pieces with gaps between them have sorted starts and sorted ends. So the pieces a call changes sit next to each other, and two searches find where they begin and end.

## Questions that lead there

1. Show `question`. After the two adds, which numbers are tracked? Which queries are true?
2. A range can be a billion wide. What could you store in place of its numbers?
3. A new range arrives. Which pieces can you copy as they are, and what happens to the others? Show `look-at-every-piece`, then step through its adds.
4. One piece ends at 14 and the next starts at 14. What should a query across 14 say? So should they stay apart?
5. Now remove a range. What can be left of a piece it cuts? Step on through the removes.
6. How many pieces did each call look at, and how many did it change? Where do the changed ones sit in the list?
7. For a query, which one piece could cover the left end?
8. The starts are sorted. What about the ends? Which list tells you where the changed pieces begin, and which where they end?
9. Show `touch-only-these`, then step through it. At each add and remove, ask what goes in place of the orange pieces.

## Traps

- **Keeping touching pieces apart.** Ask what a query across the join needs. Let them run `touching-adds`.
- **Dropping a whole piece on remove.** Ask what is left of a piece after its end is cut off. Let them run `remove-cuts-edge`.
- **Putting back only one side after a remove.** Ask what sticks out at each end when the removed range spans several pieces. Let them run `remove-spans-pieces`.
- **Reading a piece before any exists.** Ask what the first query finds. Let them run `query-empty`.
- **Missing a piece that starts exactly at the left end.** Ask whether that piece covers the left end. Let them run `single-add`.

## Prerequisites

- Sorted lists and binary search, for the first item at least, or above, a value.
- Half-open ranges, and how to tell whether two of them overlap.
