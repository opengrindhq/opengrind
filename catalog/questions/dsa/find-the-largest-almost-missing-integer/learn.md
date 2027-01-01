## Pattern

Count windows, not copies: tally each window's different numbers, then see which positions only one window covers.

## Key insight

When `k` is more than 1 and less than the length, every middle position is in at least two windows. So only an end number with no other copy can be in exactly one.

## Questions that lead there

1. Show `question`. Which numbers does the first window hold? How many windows are there?
2. How would you check one number, say 9? Show `each-number`, then step through it.
3. Each number made us read every window again. What could one read of a window tell us about all its numbers?
4. The first window holds 4 twice. How much should it add for 4? Show `tally-windows`, then step through it.
5. What goes wrong if each copy adds one? Show `every-copy`, then step through it.
6. Look down one column of the grid. What does the number of filled cells mean? Show `column-count` up to the middle positions.
7. Which positions are in only one window? Now show the two ends.
8. Is being at an end enough? Show `check-ends`, then step through it.
9. What changes when `k` is 1? What changes when `k` is the whole length?

## Traps

- **Counting every copy.** Ask: "How many windows is that?" Let them run `repeat-pair-trap`.
- **Trusting an end number without looking for another copy.** In `example-1`, 6 is at an end but all three windows hold it.
- **Using the ends rule when one window holds everything.** Let them run `repeat-pair-trap`: 5 has two copies and is still the answer.
- **Using the ends rule when `k` is 1.** Let them run `short-window`: the answer is not at an end.
- **Returning 0 when nothing qualifies.** Let them run `example-3`: the answer is -1.

## Prerequisites

- Lists, and a loop over every window of a fixed size.
- A hash map that counts, and a set that drops copies.
