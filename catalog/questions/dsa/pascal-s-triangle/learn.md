## Pattern

Dynamic programming at its simplest: build each row from the finished row above it.

## Key insight

An entry between the ends needs only two entries of the row above: the one at its own position and the one before it. That row is already finished, so each entry costs one addition.

## Questions that lead there

1. Show `question`. What do the two ends of every row have in common?
2. How many entries does row 4 have, counting rows from 0?
3. Where does the 6 come from? What are the positions of the two numbers it adds?
4. How many ways are there to choose 2 items from 4? Show `choices`. Which choices take the last item, and which leave it out?
5. So a formula can fill every cell on its own. Show `formula`, then step through it. What is it not using?
6. When you reach a new row, what do you already have? Show `from-above`, then step through it.
7. Why are both numbers in each sum sure to be final?
8. Which rows have nothing between their ends? Do they need a special case?
9. Could you keep one list and write over it from left to right? Show `written-over`, then step through it.
10. How many additions does it take for 30 rows, roughly?

## Traps

- **Updating one list from left to right.** Ask: "Is the entry to the left still the old one?" Let them run `in-place-trap`.
- **Adding the entry above and the one after it.** With each row starting at the left edge, the partner is the one before, not after. Ask what that sum reads for the middle entry of row 2: it runs past the end of row 1. Let them run `example-1`.
- **Looping over the ends too.** The first entry has nothing before it, and the last has nothing straight above it. Let them run `two-rows`.

## Prerequisites

- Lists of lists, and indexing into the previous list.
- Nested loops.
