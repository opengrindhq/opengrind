## Count from the bottom

Store the stack as a list with the bottom element first and the top element last. The middlemost element is at position `(n - 1) // 2`, counted from the bottom starting at 0. For 5 elements that is position 2. For 4 elements it is position 1, which is the first of the two middles, as the statement asks.

Keep everything before that position, keep everything after it, and join the two parts. Nothing else changes.

## Walk through

Take `[7, 3, 8, 5]`. It has 4 elements, so the position is `(4 - 1) // 2`, which is 1. The element there is 3. The part before it is `[7]` and the part after it is `[8, 5]`. Joined, they give `[7, 8, 5]`.

## Complexity

Finding the position is constant work. Building the new list copies n - 1 values: O(n) time and O(n) space.

## With only push and pop

If you can only push and pop, move the top elements into a spare stack until you reach the middle, pop and drop the middle, then move the spare stack's elements back. That is also O(n) time, with O(n) extra space for the spare stack.

## Why not recursion

A recursive version pops the top, recurses, and pushes the element back once the middle is gone. It does the same work, but it needs one call per element. A list of 100,000 values can overflow the call stack in Python, so use the loop.