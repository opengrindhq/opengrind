## Swap the ends of each block's head

Reversing letters is the easy part. The hard part is knowing which letters to reverse, above all when the string runs out in the middle of a block.

Take one block at a time. Two positions settle it: where its reversed stretch starts, and where it ends.

- **Start.** Blocks begin at places 0, `2k`, `4k` and so on. So the loop moves `start` on by `2k`, which jumps over the letters that stay.
- **End.** The stretch stops after `k` letters, or at the end of the string if that comes first. In code, `end = min(start + k, n)`.

That one `min` covers every kind of last block. With fewer than `k` letters, `end` is the string's end, so all of them reverse. With `k` or more, the stretch is the usual `k` letters.

### Reverse one stretch

The first letter of the stretch belongs where the last one is, and the last belongs where the first is. One swap finishes both. The same holds for the pair just inside them.

So put `left` on the first letter and `right` on the last. Swap, move both one place inward, and stop when they meet or cross. Moving two positions toward each other like this is called two pointers.

The picture below runs this on `abcdefghij` with `k = 4`. Watch the brace. It covers four letters in the first block, but only two in the last, because the string ends there.

<figure data-figure="swap-heads"></figure>

### Why it is correct

Within a stretch, `left` and `right` are always equally far from its two ends. So the two letters they mark need each other's places. If one letter is left in the middle, it is already in place.

Every letter belongs to one block only, so finishing one block never disturbs another. Letters past `end` in a block are never touched, which is what the question asks.

### Two traps

The loop must move on by `2k`, not `k`. The picture below moves on by `k`. It reverses `efgh`, which should have stayed.

<figure data-figure="every-chunk"></figure>

The other trap is a short last block. Some versions skip it because it has fewer than `k` letters. On `short-tail-trap`, `abcdefgh` with `k = 3`, that leaves `gh` as it was. The right answer ends in `hg`.

### Cost

Each letter is swapped at most once, and the loop skips the ones that stay. Copying the string into a list and joining it back reads all `n` letters. So the time is O(n).

The list of letters takes O(n) space. It is needed because a Python string can't be changed in place.
