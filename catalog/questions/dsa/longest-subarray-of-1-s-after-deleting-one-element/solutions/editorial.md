## Remove each element and scan for the longest run

Try each index as the one to remove. For each choice, scan the array from left to right, counting the longest run of 1s and skipping the removed index without resetting the count. The 1s on either side of the removed element join up, which is exactly what removing it does. Keep the best run over all choices.

This is correct, but for each of the n choices it reads all n elements, so it is O(n^2) time. At 100,000 elements, that is about 10 billion steps.

## One window that holds at most one zero

After removing one element, the longest run of 1s is a stretch of the original array. That stretch holds at most one zero: if it held two, removing one would still leave a zero in the run. The zero, if there is one, is the element removed. If the stretch has no zero, the removal takes one of its 1s.

So move a window across the array. Grow it on the right. When it holds a second zero, move the left edge rightward until the window holds one zero again. After each step, the window's length is a candidate. The answer is the largest window length minus one, because one element must go.

On the first example, `nums = [1, 0, 1, 1, 1, 0, 1]`:

| Right | Value | Window | Zeros | Length |
|---|---|---|---|---|
| 0 | 1 | [0..0] | 0 | 1 |
| 1 | 0 | [0..1] | 1 | 2 |
| 2 | 1 | [0..2] | 1 | 3 |
| 3 | 1 | [0..3] | 1 | 4 |
| 4 | 1 | [0..4] | 1 | 5 |
| 5 | 0 | [2..5] | 1 | 4 |
| 6 | 1 | [2..6] | 1 | 5 |

The longest window is 5, so the answer is 5 - 1 = 4.

Each index enters the window once and leaves it at most once, so this is O(n) time and O(1) space.
