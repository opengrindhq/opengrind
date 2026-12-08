You are given a list of pulse strengths, `strengths`.

Handle the packets from left to right with a stack that starts empty. For each incoming pulse `x`:

- While the stack is not empty and the pulse on its top is less than or equal to `x`, remove that top pulse and add one to the count.
- Then push `x` onto the stack.

Return the total count after all pulses are handled.

## Constraints

- `1 <= strengths.length <= 10^5`
- `0 <= strengths[i] <= 10^9`
