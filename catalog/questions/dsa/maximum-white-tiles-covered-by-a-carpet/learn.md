## Pattern

Sort the ranges, then move a window over them. Running totals count the ranges the carpet covers whole, and one sum adds the range it cuts short.

## Key insight

Some best carpet starts on the first tile of a range. As that start moves right, the carpet's end moves right too, so the first range it doesn't cover whole never moves back.

## Questions that lead there

1. Show `question`. Where would you lay the carpet, and how many W does it cover?
2. One range can hold a billion tiles. Why can't we try every tile as a start?
3. Show `slide` up to its first grid. The carpet starts on a grey tile. What can it lose when it slides right?
4. Show the second grid of `slide`. The carpet starts inside a range. What does one slide left gain, and what can it lose?
5. So which starts are enough to try?
6. How would you count the white tiles for one start? Show `scan`, then step through it. How many checks is that for 50,000 ranges?
7. Put the ranges in order. Where in that order are the ranges one carpet covers whole?
8. How many ranges can the carpet's far end cut short?
9. Say you knew how many white tiles come before each range. How would you count the ones in the whole ranges?
10. The start moves right. Can a range the carpet covered to its last tile become uncovered at that end?
11. Show `walk`, then step through it. Which way do the two markers move?

## Traps

- **Dropping the range that is cut short.** Ask whether white tiles under the end of the carpet count. Let them run `partial-tail-trap`: it gives 3, not 4.
- **Counting the cut range whole.** Ask how far into that range the carpet reaches. Let them run `example-4`: it gives 4, not 3.
- **Ending the carpet one tile too far.** A carpet of length 1 starts and ends on the same tile. Let them run `whole-line`: it gives 2, not 1.
- **Forgetting to sort.** Ask what the ranges between two markers are if the list is in any order. Let them run `unsorted-mixed`: it gives 12, with a carpet of 5 tiles.

## Prerequisites

- Sorting a list by its first value.
- Running totals: the sum of a stretch as one total minus another.
- Counting a range with both ends included: last minus first, plus one.
