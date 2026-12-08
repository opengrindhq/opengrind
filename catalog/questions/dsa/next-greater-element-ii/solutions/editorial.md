## Scan forward from each position

For each position, look at the other values one at a time, moving forward and wrapping around the end of the list, until a strictly larger value turns up. If none does, the answer is `-1`. Each position may check all n − 1 others, so this takes O(n²) time for n values and O(1) extra space. At 10,000 values the worst case is about 10⁸ steps: it can pass at this size, but it stops scaling, and the stack below does not.

## Walk the list twice with a stack

Writing the list twice, end to end, turns the ring into a line. Every position's answer lies ahead of it in that longer line, within one full lap.

Walk the longer line from left to right, and keep a stack of positions that are still waiting for a larger value. When a value arrives, pop every waiting position whose value is below it, and record this value as that position's answer. Only the first walk pushes positions, so each position waits once, and the second walk only answers the ones still waiting.

Here is `[4, 1, 3]`, walked twice:

| Step | Position and value | Action | Stack (top last) |
|---|---|---|---|
| 0 | 0, value 4 | nothing to pop, push 0 | [0] |
| 1 | 1, value 1 | 4 is not below 1, push 1 | [0, 1] |
| 2 | 2, value 3 | pop 1, answer for position 1 is 3; push 2 | [0, 2] |
| 3 | 0, value 4 | pop 2, answer for position 2 is 4; no push | [0] |

Steps 4 and 5 (values 1 and 3) pop nothing. Position 0 never finds anything larger, so its answer stays `-1`. The result is `[-1, 3, 4]`.

Each position is pushed once and popped at most once, so this takes O(n) time and O(n) extra space.
