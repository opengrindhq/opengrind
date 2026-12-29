## Pattern

Selection sort, stopped after a given number of passes: each pass fills the next position with the smallest value left.

## Key insight

Remember the position of the smallest value, not only the value. After its swap, that position in the front is finished, so the next pass starts one step to the right.

## Questions that lead there

1. Show `question`. What does the first pass change, and what does the second one do?
2. How would you find the smallest value from some position onward?
3. Now you know the value. What else do you need before you can swap?
4. Show `two-walks`, then step through it. Which of the two 1s moves, and why that one?
5. What did the first walk see but not write down?
6. If you remember only a position, can you still compare values? How?
7. Show `scan-and-swap`, then step through its first pass. Why does nothing move while `j` is walking?
8. After the first swap, does any later pass need position 0? Step through the second pass and check.
9. The last two values are still out of order. Why is that the right answer?
10. Show `after-each-pass`, then step through it. What happens when the smallest value is already in its place?
11. How many comparisons do 2,000 values and 2,000 passes need?

## Traps

- **Taking the rightmost of a tie.** Comparing with "smaller or equal" moves on to every equal value. Ask which one the rule wants. Let them run `tie-leftmost`.
- **Swapping during the scan.** Each early swap moves a value the rules don't move. Ask how many swaps one pass may make. Let them run `falling`.
- **Moving the others along instead of swapping.** Taking the smallest value out and putting it at the front shifts every value in between. Ask where the old front value should land. Let them run `example-1`.
- **Searching for the value from position 0.** An equal value may already sit in the finished front. Ask where the search may start. Let them run `repeated-values`.
- **Stopping the scan one short.** The last value must be looked at too. Let them run `far-minimum`.
- **Sorting everything.** The loop must stop after the given number of passes. Let them run `example-4`.

## Prerequisites

- Arrays and positions.
- A loop inside a loop, with the inner one starting after the outer one's position.
- Swapping two values without losing one.
