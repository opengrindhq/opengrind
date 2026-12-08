## Pick each slot in turn

Build the answer one value at a time. The first value must come from the positions that still leave `k - 1` values after it. Among those, take the smallest. If two are equal, take the left one, since it leaves more room. Then repeat for the next slot, starting just after the position you took.

Each slot scans up to `n` positions, and there are `k` slots: O(n·k) time, O(k) space for the answer. It is correct, but slow when `k` is large.

## Keep a stack of picks

Read the values left to right and keep the picks so far in a stack. When a new value is smaller than the top pick, the top can go, as long as enough values remain after this point to refill the stack to length `k`. Then push the new value if the stack has room.

Dropping a larger pick that sits before a smaller value always helps, because the smaller value now comes earlier, and that wins at the first place the lists differ.

Walk through `nums = [4, 2, 6, 1, 5, 3]` with `k = 3`:

| Value | Stack before | What happens | Stack after |
|---|---|---|---|
| 4 | [] | Nothing to drop, push | [4] |
| 2 | [4] | 4 is larger and enough values remain, so drop it, then push 2 | [2] |
| 6 | [2] | 2 is smaller, push | [2, 6] |
| 1 | [2, 6] | Drop 6, then 2. The 1 and the two values after it still fill 3 slots | [1] |
| 5 | [1] | 1 is smaller, push | [1, 5] |
| 3 | [1, 5] | Dropping 5 would leave only 2 values, one short of 3, so keep it. Push 3 | [1, 5, 3] |

Each value is pushed and popped at most once: O(n) time. The stack never holds more than `k` values: O(k) space.
