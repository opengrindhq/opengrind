## Build each label from parts

Start each label empty. Add `Fizz` when the number is a multiple of three, and add `Buzz` when it is a multiple of five. A multiple of fifteen gets both words, since both additions apply. If the label is still empty, use the number itself. This uses one pass over the numbers, so the time is O(n), and the list takes O(n) space.

## Check the cases in order

Check for a multiple of fifteen first, then three, then five, and use the number as text when none applies. Putting the combined case first means it is never caught by the single-word checks. This is the same O(n) time and O(n) space, and it reads more directly.

Take `n` equal to six. Here is the check for each number:

| Number | Checks | Entry |
|---|---|---|
| 1 | Not a multiple of 15, 3, or 5. | "1" |
| 2 | Not a multiple of 15, 3, or 5. | "2" |
| 3 | Multiple of 3, not of 15. | "Fizz" |
| 4 | Not a multiple of 15, 3, or 5. | "4" |
| 5 | Multiple of 5, not of 3. | "Buzz" |
| 6 | Multiple of 3, not of 15. | "Fizz" |

Both approaches are fast at this size, since `n` is at most 10000.
