## Insert a copy after each zero

Walk left to right. When you reach a zero, insert a second zero right after it and skip past both. When you are done, cut the array back to its original length, since anything past the end is dropped.

The answer is right, but every insert shifts all the values to its right one slot. With many zeros that adds up to O(n²) time. Space is O(1).

## Fill from the back

Count the zeros first. Each zero needs one extra slot, so the final layout is `n + zeros` slots long. Put one pointer on the last original value and another on the last slot of that layout. Copy values from the original end to the layout end, moving both pointers left. When the value you copy is a zero, write one more zero and move the layout pointer left once more. Skip any write that lands past the end.

Writing from the back is safe. The layout pointer is never behind the value pointer, so every value is copied before anything could overwrite it. Each value moves once: O(n) time, O(1) space.

Walk through `[2, 8, 0, 1, 6]`. It has one zero, so the layout has six slots and the final 6 falls off the end.

| Original index | Value | Layout slots written | Array after the step |
|---|---|---|---|
| 4 | 6 | 5, past the end (skipped) | `[2, 8, 0, 1, 6]` |
| 3 | 1 | 4 | `[2, 8, 0, 1, 1]` |
| 2 | 0 | 3, then 2 (the copy) | `[2, 8, 0, 0, 1]` |
| 1 | 8 | 1 | `[2, 8, 0, 0, 1]` |
| 0 | 2 | 0 | `[2, 8, 0, 0, 1]` |

The result is `[2, 8, 0, 0, 1]`.
