You are given a list of operations on three stacks, numbered 0, 1 and 2. All three stacks share one array, which may have as many slots as there are operations. Only the returned list is tested, not how you store the stacks.

Operation `i` works on stack `stack[i]`:

- If `value[i]` is -1, it is a pop. Remove the top value of that stack and record it. If the stack is empty, change nothing and record -1.
- Otherwise it is a push. Put `value[i]` on top of that stack. A push records nothing.

Return the recorded values, in the order the pops happen. If there are no pops, return an empty list.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `0 <= stack.length <= 100000`, and `value` has the same length.
- Each `stack[i]` is 0, 1 or 2.
- Each `value[i]` is -1 (a pop) or an integer from 0 to 100000. Values may repeat.
