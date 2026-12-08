## Scan from every start

Pick a starting position and walk right. Add one for each opening bracket and subtract one for each closing bracket. When the running count drops below zero, no balanced piece can start here or go past that point, so stop. When the count returns to zero, the piece from the start to here is balanced, so record its length.

Try every start, and keep the longest piece found. Each start takes up to n steps, so this is O(n²) time and O(1) space. It is correct, but on a string of 30,000 brackets it does hundreds of millions of steps and is too slow.

## Track unmatched positions on a stack

Walk the string once. Keep a stack of positions. Start it with -1, so the stack always has a base. An opening bracket pushes its position. A closing bracket pops the top. If the stack is now empty, this closing bracket has nothing to match, so push its position as the new base. Otherwise the balanced piece ending here starts just after the top of the stack, and its length is the current position minus that top.

Each character is pushed and popped at most once, so this is O(n) time. The stack can hold up to n positions, so the space is O(n).

Take `()(()` as an example. Each step shows the stack and the best length so far.

| Index | Character | Stack after | Best so far |
|---|---|---|---|
| start | | -1 | 0 |
| 0 | ( | -1, 0 | 0 |
| 1 | ) | -1 | 2, as 1 minus -1 |
| 2 | ( | -1, 2 | 2 |
| 3 | ( | -1, 2, 3 | 2 |
| 4 | ) | -1, 2 | 2, as 4 minus 2 is also 2 |

The answer is 2. The bracket at index 3 opens and never closes, so the pair at indexes 3 and 4 cannot join the first pair.
