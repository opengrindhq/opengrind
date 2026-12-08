## Pattern

A record that changes only at its end, read and written from that end.

## Key insight

Each operation looks only at the most recent scores, and a cancel removes the most recent one. A stack has exactly that shape, so the record can live in a stack and the total is the sum of what it holds at the end.

## Questions that lead there

1. Which end of the record does each operation touch?
2. After a cancel, what should the next double or sum see as the last score?
3. Could you keep a running total instead of the record itself? What would a cancel have to do to it?
4. If you cancel the only score on the record, what is the total?
5. What data structure lets you add, read and remove only at one end?
6. How many scores can the record hold at most?

## Traps

- **Reading a cancelled score.** Ask what the next double should double after a cancel. Let them run `cancel-then-double`.
- **Forgetting the total.** Ask what the total is after the record has been emptied. Let them run `empty-at-end`.
- **Plus after a cancel.** Ask which two scores a sum should add once a cancel has happened. Let them run `sum-after-cancel`.

## Prerequisites

- Lists and their last element.
- Why a last-in, first-out structure fits a record that changes at one end.
