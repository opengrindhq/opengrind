The values left depend on where you merge, and one merge can clear a bit in one place while the same bit survives in another. There are too many ways to merge, so we need a better question to ask.

## Try every target, from 0 up

After the merges, the array has fallen into pieces. Each piece is a run of neighbours joined into one value, their AND. A piece of `L` values costs `L - 1` merges.

We could try every way to cut the array. Each of the `n - 1` gaps is either merged or not, so there are 2^(n-1) ways. That is hopeless for 100,000 values.

So turn the question round. Fix a **target**: a number whose bits are the only ones the values left may use. Then ask for the fewest merges that get there. If that is at most `k`, the OR can be the target or less.

One scan from the left answers it. Keep the AND of the open piece. While it has a bit the target lacks, join the next value. As soon as it has none, close the piece.

The picture below does this for `nums = [1, 6, 3, 1]` with `k = 2`, first for target 0, then for target 1. Watch the red bits: a piece closes when the last one is gone.

<figure data-figure="one-target"></figure>

Closing early is always right. A longer piece costs more merges, and it takes values that the next piece could use to lose its own bits.

Values still open when the array ends can't stay as they are. They join the piece before them, one merge each. That piece still fits, because an AND never gains a bit.

Now try targets 0, 1, 2 and so on. The first one that needs at most `k` merges is the answer. The picture below does this on the first example. Side by side in one colour is one piece, and red values are left open at the end.

<figure data-figure="every-target"></figure>

### Cost

Each scan is O(n), and there is one for every number up to the answer. That is O(n · answer) time and O(1) space. The answer can be close to 2^30, about a billion, so this is far too slow.

## Drop bits from the top, greedily

Testing one target is cheap. The waste is in testing so many. **A bit is worth more than all the bits below it together:** 8 is more than 4 + 2 + 1. So losing the highest bit we can matters more than anything that happens below it.

Decide the bits one at a time, from the top. For each bit, forbid it and allow every bit below it. That is the easiest target without the bit.

- If it needs at most `k` merges, the bit can go. Every number that has it is larger than this target.
- If it needs more, the bit must stay. Any other number that matches the choices so far and lacks this bit allows fewer bits, so it fails too.

Either way, one scan rules out half of the numbers left. The picture below runs this on the first example, on the same board of targets. Counting up tested eight of them. Here four tests are enough, once the high bits that no value has are gone. Beside the board, the colours mean the same as before.

<figure data-figure="one-test-per-bit"></figure>

Each choice is final, which makes this a greedy algorithm. It is safe because a dropped bit always makes the answer smaller, whatever the lower bits turn out to be. A kept bit was kept because no answer can do without it.

The order matters. On `nums = [1, 2, 4, 8, 16]` with `k = 2`, starting from the low bits spends both merges on small savings and returns 16. The right answer is 1.

### Counting the merges

The code counts pieces instead of merges. Every piece ends as one value, so `n` values in `pieces` pieces took `n - pieces` merges. An unfinished last piece isn't counted, since it joins the piece before.

Counting it anyway is the usual mistake. On `nums = [2, 1]` with `k = 0`, target 1 can't use the 2. The 2 joins the 1, their AND is 0, and one piece closes: one merge, too many. For target 2, the 2 closes and the 1 is left open. Counted as a piece, it makes the merges look like 0, and the code returns 2. The right answer is 3.

If no piece closes at all, the target is out of reach, even with every value joined.

### Cost

There are 30 bits and one scan of the array for each. That is O(30 · n) time, about 3 million steps for 100,000 values. Only a few numbers are kept, so it is O(1) space.
