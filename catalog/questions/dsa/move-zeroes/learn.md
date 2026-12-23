## Pattern

Two pointers that move the same way through one list: one reads every place, the other marks where the next value to keep is written.

## Key insight

The write position is never past the place being read. So copying a non-zero value to it only writes over a place that has already been read, and no value is lost.

## Questions that lead there

1. Show `question`. Which values have to keep their order?
2. You may only swap two neighbors. Which swaps are safe for that order? Show `walks`, then step through it.
3. How many looks is that for 10,000 values?
4. Take one non-zero value. How many values end up in front of it? Show `collect`, then step through it.
5. What did the second list cost, and what was it protecting us from?
6. Suppose we copy straight into `nums`. Which place do we write to, and has it been read yet? Show `write-position`, then step through the reading.
7. Can the write position ever get ahead of the read position? Why not?
8. After the last value is read, what can the places at the back still hold? Step through the fill.
9. How many times is each place written?
10. Why not send each zero straight to the end with one swap? Show `swap-last`, then step through it.

## Traps

- **Swapping a zero with the back.** Ask what happens to the order of the value that comes forward. Let them run `order-trap`.
- **Stopping the zero fill early.** Ask: "Which places did you set, and which did you leave alone?" Let them run `one-short-trap`.
- **Leaving out the fill.** Ask what a copy leaves behind at the place it came from. Let them run `example-1`.
- **Building a new list and stopping there.** Ask whether that changes the list they were given. Let them run `typical-mix`.

## Prerequisites

- Walking a list with an index.
- Copying a value leaves the old one where it was; swapping doesn't.
