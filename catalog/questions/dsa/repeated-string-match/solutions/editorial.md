## Try every start in the first copy

`b` can start in the middle of one copy and end in another. So we don't know where it starts, or how many copies to join.

The obvious plan is to keep joining copies until `b` appears. But when it never appears, nothing tells us to stop.

So look at the starts instead. Every copy is the same. The first letter of the second copy is followed by the same letters as the first letter of the first copy. If `b` fails from one, it fails from the other. Only the starts inside the first copy are different.

That makes the list of starts short. From each one, compare `b` letter by letter, wrapping from the end of `a` back to its first letter. In the picture below, each row is `b` from one start.

<figure data-figure="starts"></figure>

The first start that works needs the fewest copies, because a later start only ends later. `b` ends `start + |b|` letters in, so divide that by `|a|` and round up. Here `|a|` means the length of `a`. The start matters: on `a = "abc"`, `b = "cab"`, leaving it out gives 1, but the answer is 2.

When every start in the first copy fails, the answer is -1. Watch the last row in the picture below: it begins in the second copy.

<figure data-figure="no-start"></figure>

### Cost

There are `|a|` starts, and each may compare all of `b`. That is O(|a| × |b|) time, up to 100 million comparisons here. It stores a few numbers, so it is O(1) space. It is slow when `a` is all `a`'s and `b` is `a`'s ending in one `b`: every start agrees for a long way, then fails, and the next one reads the same letters again.

## Fewest long-enough copies, then one more

We can leave the comparing to a substring search, if we know how many copies to join.

A joined string shorter than `b` can never hold it. So start from the fewest copies that are long enough: `|b| / |a|`, rounded up. Call it `copies`.

That may still be too few, because a late start pushes `b` past the end. But the start is inside the first copy, so it pushes `b` by less than one copy. **One more copy is room for every start.**

In the picture below, watch the orange letters. They hang past the end with two copies, and have room with three.

<figure data-figure="two-counts"></figure>

So only two counts need checking, `copies` and `copies + 1`. Search the smaller first, and return the first count that holds `b`.

### Why nothing is missed

If `b` appears at all, its earliest match starts in the first copy, and `copies + 1` copies hold that match. So if both searches fail, `b` never appears, and the answer is -1. The picture below shows such a case.

<figure data-figure="neither-count"></figure>

Two near-misses fail here. Checking `copies` alone returns -1 on `a = "abc"`, `b = "cab"`, but the answer is 2. Never joining more than two copies returns -1 on `a = "ab"`, `b = "babab"`, but the answer is 3.

### Cost

The longer joined string has fewer than `2 × |a| + |b|` letters. Building it takes O(|a| + |b|) time and space.

A linear-time search, such as KMP (Knuth-Morris-Pratt), keeps the whole solution at O(|a| + |b|) time. KMP never reads a matched letter again. The code uses each language's built-in search, which is fast in practice. Some built-in searches can still take O(|a| × |b|) time on strings like `aaaa…b`. If asked for a guarantee, write KMP.
