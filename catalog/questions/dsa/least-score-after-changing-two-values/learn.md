## Pattern

Sort, then measure a fixed-size block of neighbours at each place it can start.

## Key insight

The two changed values can copy a kept one, so the low score is 0 and only the spread of the kept values counts. In sorted order, only changes at the ends shrink that spread, and two changes split between two ends in three ways.

## Questions that lead there

1. Show `question`. Which two entries give the largest gap, and which two give a smallest one?
2. Suppose the two entries to change are already chosen. Show `copy-kept` at its first stage. What new values would you pick?
3. What is the low score then? What decides the high score? Show the second stage.
4. So what is the only choice left to make?
5. How would you make it with no cleverness at all? Show `every-two`, then step through it.
6. How much work is that for 100,000 values?
7. Show `inner-value` at its first stage. What happens to the spread if you change a value from the inside? And an end? Step on to check.
8. In how many ways can two changes be split between two ends? Show the last stage.
9. What do the kept values look like in each case? Show `three-blocks`, then step through it.
10. Why can't some other choice beat all three blocks?

## Traps

- **Only the two largest or the two smallest.** Ask whether the two changes must be at the same end. Let them run `one-each-end`: this idea gives 17, and the answer is 6.
- **One change at a time.** Changing the end with the wider gap, twice, looks safe. Let them run `rising-values`: it gives 19, and the answer is 12. The first change at the top gains only 1, but the second gains 15.
- **Adding the smallest gap of the kept values.** The low score is taken after the changes, and a copy makes it 0. Let them run `falling-values`, where this mistake gives 12 instead of 9.
- **Three values.** Only one value is kept, so its spread is 0. Ask what the three blocks are then.

## Prerequisites

- Sorting a list, and what it costs.
- Reading the lowest and highest value of a run of neighbours in a sorted list.
