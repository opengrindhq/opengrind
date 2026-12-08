## Fill the blanks, checking each digit against its row, column and box

A blank can take only the digits that its row, its column and its 3 by 3 box have not used. Try a digit, move on to the next blank, and when a blank has no digit left, go back to the blank before it and try its next digit. Because the puzzle has exactly one solution, the first full grid the search reaches is the answer.

Each check should be quick. Keep, for every row, column and box, the digits already used as a set of bits. A digit fits a blank when its bit is off in all three sets. Undoing a try then just clears the bits it set.

## Fill the blank with the fewest options first

The order of the blanks matters a lot. A blank with one digit left is forced. A blank with two or three is cheap to test, and a dead end shows up there at once. Each step picks the blank with the fewest digits still allowed, so the search branches little and stops early when it is wrong. In the worst case the time is exponential in the number of blanks, but on real puzzles only a few steps are needed. The space is O(blanks) for the recursion.

## Reading order

Filling the blanks row by row is also correct. It can, though, spend many steps on a dead end that a forced blank further along would have exposed at once. It is the right first attempt. The fewest-options version is the one to write when the search is slow.

## A walk through example 3

Example 3 has one blank. Its row holds eight other digits, so only one digit is left for it, and its column and box agree. Both approaches fill it on the first try, with no choice to make. Example 1 has more blanks, and there the order of the blanks is what decides how fast the search runs.
