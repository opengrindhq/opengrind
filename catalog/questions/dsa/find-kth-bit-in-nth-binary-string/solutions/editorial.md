## Build the whole string

Start with `"0"` and apply the rule `n - 1` times. Each round doubles the length, so `Tn` has `2^n - 1` bits. Then read position `k`. At `n = 20` that is about a million characters, so this approach is still workable at the stated limits. It costs O(2^n) time and O(2^n) space, so it stops being practical once `n` grows much past 20.

## Walk down one round at a time

The middle of `Tn` is position `2^(n-1)`. That position holds a `1`, the single bit that joins the two halves. If `k` is the middle, the answer is `1`, changed once for every step where the right half was taken.

If `k` is in the left half, the same bit sits in `T(n-1)`, so drop to `n - 1` and keep `k`.

If `k` is in the right half, it matches a changed copy of a position in the left half. That position is the mirror image, `2^n - k`. Move there, flip a flag that records one change, and go down a round. The flag tells you the answer at the end: `1` if the flag is off, `0` if it is on.

Walk through example three, `n = 4` and `k = 10`. The middle of `T4` is 8, and 10 is in the right half. Its mirror is `16 - 10 = 6`, so the flag turns on. Now `n = 3` and `k = 6`. The middle of `T3` is 4, and 6 is in the right half. Its mirror is `8 - 6 = 2`, so the flag turns off. Now `n = 2` and `k = 2`, the middle of `T2`. The flag is off, so the answer is `1`.

Each round takes constant work and there are `n` rounds, so this is O(n) time and O(1) space.
