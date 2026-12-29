## Find the value, then its place

The rules spell out what each pass does. The care goes into three details: which of two equal values moves, where the old value goes, and when to stop.

Start with one pass, filling position `k`. A direct way takes two walks over the values from `k` onward:

1. The first walk finds the smallest value.
2. The second walk finds the first position that holds it.

Then swap that position with position `k`. The picture below does one pass on `[2, 1, 2, 1]`. Watch which of the two 1s moves.

<figure data-figure="two-walks"></figure>

Walk 2 stops at the first match, so it finds the leftmost 1. That is the tie rule. Moving the other 1 would give `[1, 1, 2, 2]`, but the answer is `[1, 2, 2, 1]`.

Walk 2 must start at `k`, not at position 0. An earlier pass may have placed an equal value at the front, and that one is finished.

Do this `passes` times on a copy of the list. For 2,000 values and 2,000 passes, walk 1 alone makes about 2 million comparisons. That is fast enough, but walk 2 only repeats work. We already stood on that position once and forgot it.

## Scan and swap

So remember the position instead of the value. If `smallest` is a position, then `a[smallest]` gives the value too. One walk is enough.

Start with `smallest = k`. Look at each later value. When one is strictly smaller, move `smallest` to it. After the last value, swap `a[k]` with `a[smallest]`.

The picture below runs both passes on `[5, 8, 2, 6]`. Nothing moves while `j` is still walking, because a smaller value may still come.

<figure data-figure="scan-and-swap"></figure>

The next picture shows the first example, one whole pass per step. In its second pass, the smallest value is already in place. The code swaps it with itself, which changes nothing.

<figure data-figure="after-each-pass"></figure>

This is selection sort, stopped early. With `passes` equal to the length, it sorts the whole list.

### Why it is correct

A pass puts the smallest remaining value at position `k`. Every value after it is at least as big, so no later pass needs that position. The next pass starts one step to the right, exactly as the rules say.

Ties work because the test is strict. An equal value further right is not smaller, so `smallest` stays on the leftmost one. Writing `<=` instead would move it to the rightmost one.

### Why not just sort the front?

The final list has the `passes` smallest values at the front, in order. It is tempting to sort, copy those over, and leave the others in their old order. But a swap also moves the value it pushes out. In the first example, the 5 lands where the 1 was. The answer is `[1, 2, 9, 5, 7]`, not `[1, 2, 5, 9, 7]`.

### Cost

Each pass looks at up to `n` values, so the time is O(n × passes). The most work comes when `passes` equals `n`: `n(n - 1)/2` comparisons, about 2 million for 2,000 values.

The copy takes O(n) space. It is needed because `nums` must not change. Beyond it, only a few positions are stored.
