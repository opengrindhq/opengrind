## Add up every stretch

Try every stretch of values. For each start and end, check that the values strictly rise, add them up, and keep the largest total.

Checking a stretch takes up to n steps, and there are about n²/2 stretches, so this is O(n³) time and O(1) extra space. With at most 100 values, that is a small amount of work, and it passes every test. It is a good first answer, because it is simple to get right.

## Carry one running total

Walk from left to right, and keep the total of the rising stretch that ends at the current value.

When the next value is bigger than the one before it, the stretch continues, so add the value to the total. When it is not bigger, the old stretch is over. Nothing before that point can help a stretch that starts at the new value, so start a new total there. After each step, keep the largest total seen.

Take `[4, 9, 2, 6]`:

| Value | Rises from before? | Total of this stretch | Largest so far |
|---|---|---|---|
| 4 | (first value) | 4 | 4 |
| 9 | yes | 13 | 13 |
| 2 | no, so restart | 2 | 13 |
| 6 | yes | 8 | 13 |

The answer is 13.

This reads each value once, so O(n) time and O(1) space.
