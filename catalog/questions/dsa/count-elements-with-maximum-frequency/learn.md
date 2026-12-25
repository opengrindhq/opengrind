## Pattern

Count first, then read the answer off the counts.

## Key insight

One reading gives every value's count. Every count equal to the top one goes into the total in full, because a value's count is also how many elements hold it.

## Questions that lead there

1. Show `question`. Which value appears most often here, and how did you find out?
2. How would you get the count for one position with nothing but a scan? Show `scan-each-position`, then step through it.
3. Which of those scans told you nothing new?
4. What could you remember so that each box is read only once? Show `count-once`, then step through it.
5. Halfway through the list, can you already say which count is the highest? Why not?
6. Three values share the top count here. Which of them go into the answer?
7. Does a value that appears twice add one or two? Show `add-top`, then step through it.
8. Could any element be counted twice?

## Traps

- **Choosing one value.** Ask what happens when several values share the top count. Let them run `three-way-tie`, where returning the top count gives 2 and the answer is 6.
- **Counting values instead of copies.** Ask how much one value that appears four times adds. Let them run `trap-distinct-count`, where counting values gives 1 and the answer is 4.
- **Keeping only the largest number among the ties.** Ask whether the size of a number decides anything here. Let them run `trap-largest-value`, where that gives 2 and the answer is 4.

## Prerequisites

- A loop over a list.
- A hash map from a value to its count.
