You are given a list of integers `strengths`, the strengths of pulses in the order they arrive.

Handle the pulses from left to right, with a stack that starts empty. For each pulse `x`:

- While the stack is not empty and its top pulse is less than or equal to `x`, remove that top pulse and add one to a count.
- Then push `x` onto the stack.

Return the count after every pulse is handled. Pulses still on the stack at the end are not counted.

<figure data-figure="question"></figure>

## Constraints

- `1 <= strengths.length <= 10^5`
- `0 <= strengths[i] <= 10^9`
- Strengths may repeat.
