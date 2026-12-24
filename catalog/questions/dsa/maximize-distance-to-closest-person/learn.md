## Pattern

One pass over the filled spots of a row, where each empty stretch between them is settled by its single best spot.

## Key insight

Between two people, a seat's two distances add up to the gap. So the smaller one is at most half the gap, rounded down, and the middle seat reaches it. A run at an end of the row has one person beside it, so its best seat is the one at the end.

## Questions that lead there

1. Show `question`. For one empty seat, which person decides its score?
2. How would you find the answer with no cleverness at all? Show `every-seat`, then step through it.
3. How many checks could that take for 20,000 seats?
4. Look at the finished scores between seats 3 and 7. What shape do they make?
5. Show `halfway` up to the two distances. What happens to each distance as you move one seat right? What do the two add up to?
6. So how large can the smaller of the two be? Now show the best seat.
7. What about the empty seats before the first person, or after the last one? Who is near them?
8. So how many seats need a score in each run? Show `runs`, then step through it.
9. What does the rule give when two people sit side by side?

## Traps

- **Ignoring the ends of the row.** Ask: "How far is the first seat of the row 0, 0, 0, 1 from the person?" Let them run `ends-trap`.
- **Halving the number of empty seats, not the gap.** Ask how far the middle seat of 1, 0, 0, 0, 1 is from each person. Let them run `middle-even-gap`.
- **Halving the runs at the ends too.** Ask who sits on the far side of the last run. Let them run `far-end-single`.
- **Rounding up.** Ask for the score of each seat when the gap is 5. Let them run `middle-odd`.

## Prerequisites

- Walking a list once and remembering the last value seen.
- Whole-number division, and what it means to round down.
