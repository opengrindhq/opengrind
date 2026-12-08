## Scan once and match as early as possible

Keep a pointer into `str2`, starting at its first letter. Walk through `str1` once. For each letter, ask whether it can stand for the letter the pointer is waiting for, either as it is or bumped one step. A `z` bumps to `a`. If it fits, use it and move the pointer on. If not, skip it. When the pointer reaches the end of `str2`, the answer is `true`.

Taking the earliest fit is safe. The letters of `str2` must be matched in order, so each one only needs some position after the previous match. An early position that fits leaves at least as much of `str1` for what comes next as a later one would. Each position is used for at most one letter, and the operation only ever moves the letter at that position.

Each letter of `str1` is looked at once: O(n) time, where n is the length of `str1`, and O(1) space.

Walkthrough on `str1 = "xbz"` and `str2 = "ya"`. The pointer waits for `y`. The `x` bumps to `y`, so it matches, and the pointer moves on to `a`. The `b` bumps to `c`, which is not `a`, so it is skipped. The `z` bumps to `a`, which matches, and the pointer reaches the end. The answer is `true`.
