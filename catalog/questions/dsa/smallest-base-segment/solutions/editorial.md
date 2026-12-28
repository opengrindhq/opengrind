## Try each copy count

Two things are unknown: how many copies to use, and which letters go in the segment. The number of copies comes first, because the fewest copies wins before any alphabetical order counts.

Suppose we fix the number of copies. All copies are the same, so they share each letter's count equally. Take three `t`'s over two copies. One `t` in each gives only two, so each copy must hold two. In general, a copy must hold the count divided by the copies, rounded up.

Add those shares up. If they fit in `segmentSize` slots, this many copies works.

The picture below uses the fourth example, with a segment of 5 slots. Each step adds a copy and writes out the letters one copy must hold. Watch the rows get shorter until one fits.

<figure data-figure="one-more-copy"></figure>

Three copies need only four letters each, so one slot is spare. It may hold any letter, and the smallest is `a`. Put it at the front and the answer is `aacct`.

Some inputs have no answer. Every different letter needs a slot of its own, however many copies there are. In the third example, `x`, `y` and `z` can't share two slots, so return `-1`. If each different letter does have a slot, enough copies always work.

With `k` copies we write at most `n / k` letters plus one for each letter of the alphabet. Here `n` is the length of `missingData`. Added over every `k`, that is O(n log n). The answer itself has `L` letters, where `L` is `segmentSize`, so the time is O(n log n + L). The first try writes all `n` letters, so space is O(n + L).

## Fewest copies, then fill

The first approach may still try close to 100,000 counts, one after another. But the rows above never grew as copies were added. **A larger number of copies never makes a copy's share bigger.**

So one try settles many counts:

- If the letters fit, the fewest copies is this count or a smaller one.
- If they don't fit, every smaller count fails too.

Trying the middle count each time is called binary search on the answer. The picture below runs it. Each try crosses out a whole side.

<figure data-figure="rule-out"></figure>

Three tries settle ten counts here. For 100,000 counts, 17 tries are enough.

Now build the segment, one slot at a time from the left. An earlier slot matters more than all the later ones, so each takes the smallest letter it can. That is `a` while an `a` is owed or a slot is spare. After that, every open slot is promised to an owed letter, so take the smallest one owed.

<figure data-figure="fill-slots"></figure>

### Why it's correct

The search never throws away the fewest count. It crosses out only counts that fail, or counts larger than one that works.

The segment must hold every owed letter, and only the spare slots are free. Turning a spare slot into any letter but `a` makes the string larger. With the letters chosen, alphabetical order is the smallest order.

Where the spare slots go matters. On `pad-at-end-trap`, the segment has 5 slots and the letters are `mmm`. Adding the spare `a`'s at the end gives `mmmaa`, but `aammm` is smaller.

### Cost

Counting the letters takes O(n). Each try looks at 26 counts, and there are about log n tries. Filling the `L` slots takes O(L), since finding the smallest owed letter checks at most 26 counts. In all, that is O(n + L + 26 log n) time. The answer takes O(L) space, and the 26 counts are a fixed amount.
