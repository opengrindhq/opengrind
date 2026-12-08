## Try every order

Some sticker must supply the first letter still missing from the target. So, for each sticker with that letter, cut its letters out, and solve the rest of the target the same way. Keep the smallest count that works.

This is correct, but nothing is remembered. The same leftover letters come up again through different sticker orders, so the work can grow very fast. With S stickers and a target of length L, the search can try up to S choices at each of up to L steps: time is O(S^L) in the worst case, and space is O(L) for the recursion.

## Remember each leftover

The answer depends only on which letters are still missing, not on the order they were cut. So store the answer for each leftover, keyed by its letters in sorted order, and reuse it when the same leftover shows up again.

A 15-letter target has at most 2^15 leftovers, since each leftover is a sub-multiset of the target. Each one tries at most 50 stickers, and each try updates at most 26 letter counts. Time is O(2^L × S × 26) at worst, and space is O(2^L) for the stored answers.

Walk through `banana` with `bat` and `tan`. The sorted leftover is `aaabnn`. Its first letter is `a`, so try `bat`: the leftover becomes `aann`. Its first letter is `a` again, so try `tan`: the leftover becomes `an`. One more `tan` clears it. That is three stickers. A missing letter, such as the `z` in `xyz` with only `xy`, makes the leftover impossible, and the answer is -1.
