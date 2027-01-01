## Copy one bit at a time

The places we copy into are not empty. They hold old bits, and every one of them must go, even where the copied bit is a 0.

Start simple. Bit 9 goes to bit 19, bit 8 to bit 18, and so on down to bit 0. So make ten passes, and move one bit in each.

`answer` starts as `n`. In pass `i`, `(n >> i) & 1` reads bit `i`: the shift brings it down to place 0, and `& 1` drops everything above it. Its new place is `target = i + 10`. If the bit is 1, OR with `1 << target` sets that place. If the bit is 0, AND with `~(1 << target)` clears it, since that number has a 1 everywhere except there.

The picture below runs this on the fourth example. Watch the passes where a 0 lands on an old 1.

<figure data-figure="one-at-a-time"></figure>

Each pass writes one place, and together they write bits 10 to 19 once each. No pass writes bits 0 to 9, so every bit read is the original.

There are always ten passes, so this is O(1) time. It keeps a few numbers, so O(1) space.

## Mask and shift

All ten bits move the same distance, ten places. So one shift can move them together, if their new places are emptied first.

This needs a bit mask, a number whose 1s pick the bits to work on. `0x3FF` is 1023, which is ten 1s in binary. It does two jobs:

- `n & 0x3FF` keeps bits 0 to 9 and turns the rest to 0. That is `low`, the bits to copy.
- `0x3FF << 10` has its ten 1s at bits 10 to 19. `~` flips it, so `n & ~(0x3FF << 10)` clears those places and keeps all the others.

Then `low << 10` lines the copy up with the empty places, and OR puts it in. The picture below does both on the fourth example. Its last row shows what happens without the clear.

<figure data-figure="clear-then-copy"></figure>

### Why it's correct

OR can turn a 0 into a 1, but never a 1 into a 0. In bits 10 to 19, `answer` is all zeros, so OR leaves exactly the copy. Outside them, `low << 10` is all zeros, so OR leaves `answer` as it was, which is still `n`.

Skipping the clear is the usual mistake. The test `old-bit-only` has `n = 1024`, where only bit 10 is set. The low bits are all 0, so the answer is 0. Without the clear, the old bit stays and the code returns 1024.

The other direction fails too. Code that builds the answer from `low` alone, as `(low << 10) | low`, loses everything above bit 19. The test `high-bit-kept` has bit 20 set and catches it.

### Cost

It takes a few operations and no loop: O(1) time and O(1) space. The ten passes are O(1) as well, but this does far less work.
