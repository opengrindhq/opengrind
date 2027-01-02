## Pattern

Sort, then one pass that counts how long each stretch of neighbours is.

## Key insight

Taking out `k` neighbouring lines opens a gap `k + 1` cells across. In sorted order, lines that are neighbours on the board are neighbours in the list, so one pass finds the widest gap.

## Questions that lead there

1. Show `question`. If you take out only horizontal line 5, how tall is the gap it leaves?
2. Take out horizontal lines 2 and 3. Which lines are left around the gap, and how many cells lie between them?
3. Does taking out a vertical line change how tall a hole is? So how could you split the work?
4. Say the tallest gap is 3 and the widest is 4. What is the largest square, and which line would you leave in? Show `two-directions`, then step through it.
5. How would you find the widest gap in one list with no cleverness? Show `grow`, then step through it.
6. In `grow`, which work is done more than once? What makes finding the next line slow?
7. How could the list be arranged so the next line on the board is always in the same place?
8. Now compare each line with the one before it. What does a difference of one tell you? What does a bigger one tell you? Show `scan`, then step through it.
9. The board can be a billion cells wide. Does that change the cost?

## Traps

- **Reading the list in the order given.** Neighbours on the board can be far apart in the list. Let them run `in-order-trap`: the code says 9, and the answer is 16.
- **Counting lines instead of cells.** Ask: "One line gone. How many cells joined?" Let them run `example-1`: three lines go, and the gap is 4, not 3.
- **Multiplying the two gaps.** Ask whether the hole is still a square. Let them run `row-of-lines`, with a gap of 11 one way and 2 the other.
- **Treating the whole list as one gap.** A line that isn't in the list stays and ends the gap. Let them run `gap-in-middle`, where line 4 stays between 3 and 5.

## Prerequisites

- Sorting a list, and a single pass over it.
- Comparing each item with the one before it.
