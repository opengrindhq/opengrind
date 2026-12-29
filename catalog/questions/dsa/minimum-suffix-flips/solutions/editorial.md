## Flip at each wrong bit

One operation fixes a bit and disturbs every bit after it. So it is not clear which flips to make, or in what order.

Start at the left end. The first bit can only be changed by a flip from index 0, because every other flip starts after it. If that bit is wrong, the flip from index 0 is forced.

Now move right, one bit at a time. The bits behind us are already right. If the current bit is wrong, there are three places a flip could start:

- **Further left:** it would break a bit that is already right.
- **Further right:** it would miss the current bit.
- **Right here:** this is the only one left.

The picture below does this on the fourth example, `target = 101100`. Each step checks one bit of `s` and fills one more row. Watch the blue cells: a flip rewrites everything up to the end.

<figure data-figure="rewrite"></figure>

This gives the right answer, because no step has a choice. The order of flips never matters, and flipping twice from the same place changes nothing. So each place is used once or not at all, and the walk decides which.

The rewriting is what costs. On `1010…` every bit is wrong when we reach it, so every step rewrites the rest of the string. For 100,000 bits that is about 5 billion writes. It is O(n²) time, and O(n) space for `s`.

## Count the switches from a zero start

After a flip, the whole tail of `s` holds one value: all ones or all zeros. So we don't need to store the tail. One remembered bit is enough.

There is a simpler way to see the same count. Don't look at the bits. Look at each pair of neighbours, and ask if they are equal or different.

The picture below makes one flip and compares the signs between neighbours before and after it.

<figure data-figure="one-pair"></figure>

**One flip changes exactly one pair of neighbours**, the pair where its tail begins. For a flip from index 0, that pair is the first bit and an imaginary `0` in front of the string.

Call a pair that differs a switch. At the start, `s` is all zeros, so it has no switches. Each switch in `target` has to be made by a flip, and one flip can't make two. So we need at least one flip for every switch.

That many is also enough. Flip once at each switch, and every pair of neighbours matches `target`. The `0` in front is the same for both, so every bit matches too.

So read `target` once and compare each bit with the one before it. The first bit is compared with `0`. This is a greedy scan: each decision is made once and never changed.

The picture below counts the same example. Each flip is a bar that runs to the end, and a new bar appears only where two neighbours differ.

<figure data-figure="switch-bars"></figure>

Four pairs differ, so the answer is 4. The first picture made the same four flips, but rewrote the string each time.

### The mistake to avoid

It is easy to compare only the bits inside `target` and forget the `0` in front. On `target = 11` the two bits are equal, so that count is 0. But `s` starts as `00`, so one flip is needed. Example 2 catches this.

Counting groups of ones fails too. On `0110` there is one group, but the answer is 2. One flip starts the ones, and another ends them.

### Cost

Each bit is compared once, so this is O(n) time. We keep the count and one remembered bit, so it is O(1) space.
