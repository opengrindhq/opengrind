## Flip for real and keep scanning

A move fixes one zero, but it also turns over every value after it. So it is not clear which moves to make.

Start at the left end. Only a flip from index 0 can change the first value, because every other flip starts after it. If that value is `0`, the flip from index 0 is forced.

Now walk right, one value at a time. The values behind us are already `1`. If the current value is `0`, a flip has to start somewhere:

- **Further left:** it would break a value that is already `1`.
- **Further right:** it would miss the current value.
- **Right here:** this is the only place left.

The picture below does this on the fourth example, `nums = [1, 0, 0, 1, 1, 0]`. Each step checks one value and fills one more row. Watch the blue cells: each flip rewrites everything up to the end.

<figure data-figure="rewrite"></figure>

The count is right, but the rewriting is slow. When the values alternate from `0`, every value is `0` by the time we reach it. For 100,000 values that is about 5 billion writes. It is O(n²) time, and O(n) space for the copy.

## Track the flips with one flag

We rewrite the tail only so that we can read each value later. But a value depends on just two things: what it was given as, and how many flips have reached it.

The picture below shows a `0` and a `1` after none, one, two and three flips.

<figure data-figure="odd-or-even"></figure>

**Two flips cancel out, so only odd or even matters.** Whether a count is odd or even is called its parity, and one flag can hold it.

A flip runs to the end of the array, so every flip made so far reaches the value we are at. That is why one flag serves the whole walk. It starts at `0` and turns over with each flip.

At each value `x`, work out what it reads now: `value = x ^ flipped`. The `^` is XOR. It keeps `x` when the flag is `0`, and gives the opposite when the flag is `1`. If the result is `0`, count a flip and turn the flag over.

The picture below makes the same walk on the same example. The array is never rewritten. Each flip is a bar that runs to the end. The flag on arrival at a value says whether an odd or even number of earlier bars reach it.

<figure data-figure="flag-walk"></figure>

Look at indices 1 and 2. Both are given as `0`, but only the first needs a flip. Index 3 is given as `1`, and it does need one.

### Why this is the fewest

The order of the moves never matters, and using the same index twice changes nothing. So each index is used once or not at all.

The walk settles each index in turn, and it never has a choice. Only one set of flips makes every value `1`, and this walk finds it. Always taking the forced step and never going back is a greedy scan.

### The mistake to avoid

It is easy to test the given value and forget the flips behind it. That only counts the zeros. On `[0, 0]` it gives 2, but one flip from index 0 fixes both. On `[1, 1, 0, 1]`, the first example, it gives 1 instead of 2.

The flag must also turn over, not just turn on. On `[0, 1, 0]`, a flag that stays at `1` after the first flip gives 2 instead of 3.

### Cost

Each value is read once, with constant work, so this is O(n) time. We keep a count and a flag, so it is O(1) space.
