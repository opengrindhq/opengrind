## Pattern

Run-length grouping: split the string into stretches of equal letters, then compare each length with the largest one.

## Key insight

Blocks can only grow. So the longest block sets the smallest common length that works, and any larger length adds letters to every block for nothing.

## Questions that lead there

1. Show `question`. What are the blocks in this string, and how long is each one?
2. Suppose every block had to be 4 letters long. How many letters would you add to each?
3. You don't know the right length. What could you do with no cleverness at all? Show `every-length`, then step through it.
4. Why are lengths 1 and 2 crossed out?
5. From length 3 on, how does the total change at each step? Why by exactly that much?
6. So which length is always the best one, and how do you find it without trying the others?
7. How would you measure the blocks in one walk over the string? Show `find-blocks`, then step through it.
8. You have the lengths and the target. What does each block add to the answer? Show `pad`, then step through it.
9. What does the code do when the string is one single block?

## Traps

- **Adding one letter for each short block.** Ask: "How many letters is that block missing?" Let them run `four-then-two`.
- **Comparing all the a's with all the b's.** Ask whether blocks that are apart can be counted together. Let them run `three-equal-blocks`.
- **Losing the last block.** Code that saves a block only when the letter changes never saves the last one. Let them run `example-2`, where the last block is the short one.
- **Using the shortest block as the target.** Ask what would have to happen to the longer blocks. Let them run `long-then-short`.

## Prerequisites

- Walking a string with an index and a nested loop that moves it on.
- Finding the largest value in a list.
