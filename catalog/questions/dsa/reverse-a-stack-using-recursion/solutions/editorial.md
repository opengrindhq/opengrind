## Recursive insert at the bottom

Reversing a stack means the top ends up at the bottom and the bottom ends up at the top. Pop the top element first and set it aside. Reverse the rest of the stack with the same function, which is a smaller stack. Now the set-aside value has to go to the very bottom of the reversed rest.

Placing a value at the bottom needs a helper. If the stack is empty, push the value and stop. Otherwise pop the top, place the value at the bottom of what is left, and push the popped value back. The helper only ever touches the values above the bottom, and it puts each one back in its place.

Take `[1, 2, 3]`, with 3 on top. Pop 3. Reverse `[1, 2]`: pop 2, reverse `[1]` (nothing to do), and place 2 at the bottom of `[1]`, giving `[2, 1]`. Now place 3 at the bottom of `[2, 1]`: pop 1, place 3 at the bottom of `[2]`, which pops 2, places 3 in the empty stack and pushes 2 back to give `[3, 2]`, and then push 1. The result is `[3, 2, 1]`.

Reversing a stack of n values calls the helper n - 1 times, and each call walks past every value above the bottom, so the time is O(n²). The recursion keeps one frame per value, so the extra space is O(n), which the statement allows.
