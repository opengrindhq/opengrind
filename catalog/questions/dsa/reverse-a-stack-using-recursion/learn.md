## Pattern

Peel off one element, solve the smaller problem, then put the element back in the right place.

## Key insight

If the rest of the stack is already reversed, the element you set aside belongs at the bottom. So the whole problem reduces to placing one value at the bottom of a stack, and that can be done with recursion too.

## Questions that lead there

1. If you could see the top, what would the reversed stack need to look like?
2. Which value must end up at the bottom, and where is it now?
3. Once the rest is reversed, where does the set-aside value go?
4. How do you reach the bottom of a stack when you can only touch the top?
5. What has to happen to each popped value on the way back?

## Traps

- **Swapping the ends.** Ask what happens to the middle values. Let them run `four-ends-trap`.

## Prerequisites

- Recursion with a base case and a smaller subproblem.
- The stack operations push, pop and checking for empty.
