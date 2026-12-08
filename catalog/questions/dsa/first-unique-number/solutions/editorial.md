## Count the whole line again on each show

Keep the values in a list in arrival order. showFirstUnique counts how many times each value appears, then walks the list and returns the first value whose count is 1, or -1 if there is none. add just appends. This is correct and short. But every show reads the whole line, so with a line of a hundred thousand values and tens of thousands of calls, the total work is far too large.

## Keep counts, and drop repeated values from the front (optimal)

Two facts make this cheap. A value that appears twice never becomes unique again, because a count only goes up. So a value that has repeated and reached the front can be dropped for good. And the first unique number is always the front of the line once every repeated value in front of it has been dropped.

The line is a queue of every value in arrival order, and a count for each value. add appends the value and raises its count. showFirstUnique drops values from the front while their count is more than 1, then returns the front, or -1 if the line is empty. A value is dropped at most once, so the work over all calls is bounded by the number of values added plus the number of calls.

Walking the first example, the line starts as 7, 4, 4, 9:

| Call | Line after the call (counts) | Returns |
|---|---|---|
| show | 7 (1), 4 (2), 4 (2), 9 (1) | 7 |
| add(9) | 7, 4, 4, 9, 9 | |
| show | 7 (1), 4 (2), 4 (2), 9 (2), 9 (2) | 7 |
| add(7) | 7, 4, 4, 9, 9, 7 | |
| show | 7 (2) and 4 (2) are dropped | -1 |

Each add and the drops over a whole run cost O(1) amortized. The space is O(n) for the queue and the counts.
