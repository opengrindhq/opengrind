You have three stacks of positive integers, `stack1`, `stack2` and `stack3`. Each is listed from bottom to top, so its last item is the top. A move removes the top item of one stack.

Make any number of moves, or none, so that all three stacks have the same sum. Return the largest sum they can share.

An empty stack has a sum of 0. So emptying all three always works, and the answer is 0 when no larger sum can be shared.

<figure data-figure="question"></figure>

## Constraints

- `1 <= stack1.length, stack2.length, stack3.length <= 10^5`
- `1 <= stack1[i], stack2[i], stack3[i] <= 10^4`
