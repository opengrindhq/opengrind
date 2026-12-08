## Pattern

One pass over a log, keeping a running total per key, then one pass over the totals to pick the best.

## Key insight

Only the booking events add to a room's total. A release just frees the room again. Ids have the same length, so the tie-break is a plain comparison of the two ids.

## Questions that lead there

1. Which sign tells you a room was booked? Does a release add anything to the answer?
2. What do you need to remember about each room while you read the log?
3. After the last event, how would you find the room with the most bookings?
4. Two rooms have the same number of bookings. Which one does the problem want?
5. Can you do all of it in one pass over the log, plus a short scan of the totals?

## Traps

- **Counting releases too.** Ask what a minus event should add to a room's total. Let them run `freed-room-tie`.
- **Keeping the first room that reaches the top.** Ask which room the problem wants when two rooms tie. Let them run `lex-tie-far-apart`.

## Prerequisites

- Reading a list of strings and slicing parts of them.
- Storing a total for each key and looking up a key's total.
