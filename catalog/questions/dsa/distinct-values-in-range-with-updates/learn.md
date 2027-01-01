## Pattern

A moving window over the queries in a sorted order, with the number of updates done as a third thing that moves. This is Mo's algorithm with updates.

## Key insight

Moving one end by a position, or doing or undoing one update, changes the count by at most one. All the operations are known at the start, so the queries can be sorted to keep the number of such steps small.

## Questions that lead there

1. Show `question`. What does the third line change for the queries after it?
2. How would you answer the operations with no cleverness at all? Show `reread`, then step through it.
3. Look down column 3 of the finished picture. What work was done again and again?
4. Suppose one range is counted, and the next is one position longer. What do you need to know about the new value?
5. And when a value leaves, when does the count drop? Show `one-step`, then step through it.
6. An update lands inside the window. What does it do to the tally? And outside the window?
7. Must the queries be answered in the order they were asked? What must each one still see?
8. If you go back to an earlier query, what has to happen to the updates? Show `swap`, then step through it. What does each update hold after it is done?
9. Three things move now. What goes wrong if the left end jumps across the list on every query?
10. Sort by the exact left end, and where does the right end go? What if you only ask for the left end's block? Show `order`, then step through it.
11. Larger blocks mean fewer pairs of blocks. What gets cheaper, and what gets dearer?

## Traps

- **Changing the list but not the tally.** An update inside the window must take the old value out and put the new one in. Let them run `limit-swap`.
- **Changing the tally for an update outside the window.** The cell isn't counted, so the tally must stay. Let them run `example-4`.
- **Never undoing.** After sorting, a query can come before updates that are already done. Let them run `example-4`.
- **Returning answers in sorted order.** Each query must carry its place in the output. Let them run `example-4`.
- **Applying all the updates first.** An early query must not see a later change. Let them run `query-before-update`.

## Prerequisites

- A window with two ends, and a tally of the values inside it.
- Sorting by several keys.
- Reading a cost with a fractional power, such as n^(2/3).
