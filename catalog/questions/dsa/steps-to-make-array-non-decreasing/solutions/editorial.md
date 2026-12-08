## Simulate every step

Do exactly what the statement says. Each step builds the next array by keeping every element that is not smaller than the one before it, judged on the array at the start of the step. Repeat until nothing is removed, and count the steps. Each step is linear in the array length, but the number of steps can itself be close to n, so the total is O(n × steps), which is O(n²) in the worst case. That is too slow for 100,000 numbers when most of them are removed one at a time.

## Left to right with a stack

Look at one element. It is removed in the step after the last element between it and the nearest bigger value on its left has gone. So if each element between them is removed in step `r`, the element itself goes in step `r + 1`. Only the largest of those removal steps matters.

Scan from left to right and keep a stack of indices. For the current value, pop every index whose value is at most the current value, and take the largest removal step among them. If something is still left on the stack, the current element is removed one step after that. If the stack is empty, nothing bigger sits in front of it, so it is never removed. The answer is the largest removal step over all elements. O(n) time and O(n) space.

On `[8, 3, 5, 5, 2, 6]`, the stack gives these removal steps:

| Index | Value | Removed in step |
|---|---|---|
| 0 | 8 | never |
| 1 | 3 | 1 |
| 2 | 5 | 2 |
| 3 | 5 | 3 |
| 4 | 2 | 1 |
| 5 | 6 | 4 |

The largest is 4, which matches the simulation.
