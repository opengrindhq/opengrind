## Fold the values by XOR

The array has `n` values, and each one is `start + 2 * i`. The answer is the XOR of all of them. XOR can be applied in any order, so you don't need the array. Keep one running value, start it at 0, and XOR each value into it as you build it.

With `n = 3` and `start = 1`, the values are 1, 3 and 5. Starting from 0:

- 0 XOR 1 is 1.
- 1 XOR 3 is 2.
- 2 XOR 5 is 7.

The answer is 7.

The loop runs `n` times and does a constant amount of work each time. That is O(n) time and O(1) space. With `n` at most 1000, that is far below any limit, so there is no need for a shortcut formula.

Addition is not the same as XOR. Adding 1, 3 and 5 gives 9, not 7. Keep XOR for every step.
