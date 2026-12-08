## Scan the stack when asked

Keep the values in a plain list. Push and pop add or remove at the end, and top reads the end, so those three are constant time. get_min can look through the whole list and return the smallest value. That is always correct, but each get_min takes time proportional to the stack size: O(n) per call in the worst case. It does not meet the O(1) per call that the statement asks for. With at most 30,000 calls it still runs within the limits, but the cost per call grows with the stack.

## Keep a stack of minimums beside the values

Keep a second stack with the same height as the first. Each entry says the smallest value at or below its position. Push the new value, and put the smaller of it and the current top minimum beside it. Pop removes both tops, so what is left is exactly what was there before the value came. get_min just reads the top of the minimum stack.

Take the first example: push 5, then push 3. The values stack holds 5 then 3, and the minimum stack holds 5 then min(3, 5) = 3. get_min reads 3. Pop removes the 3 from both stacks, so the top is 5 and get_min reads 5 again.

Every call does a fixed amount of work, so each call is O(1) time. The extra stack adds one entry per value: O(n) space.
