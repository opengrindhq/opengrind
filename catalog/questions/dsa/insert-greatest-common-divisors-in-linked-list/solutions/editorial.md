## Walk the pairs, trying every divisor

There are two small jobs here. One is to put a node into a list without losing the rest of it. The other is to find the number that goes in the node.

### Filling the gaps

Keep `node` on the first node of a pair and `nxt` on the second. Point the new node at `nxt` first, then point `node` at the new node. Then move `node` to `nxt`.

The picture below walks the last example. Watch where `node` lands after each insertion.

<figure data-figure="fill-gaps"></figure>

`node` steps past the new node, never onto it. If it landed on the 3 just added, the next pair would be 3 and 6. That needs another 3, and the walk would never leave the first gap.

### Finding the number

The largest number that divides both values is their greatest common divisor (gcd). It can't be larger than the smaller value. So start there and count down, and stop at the first number that divides both.

The picture draws each value as a rod. A number divides both values when copies of it fill both rods with nothing left over.

<figure data-figure="every-piece"></figure>

Counting down makes the first hit the largest. The search always ends, because 1 divides everything.

A list of `n` nodes has `n - 1` pairs. With values up to `V`, each pair takes at most `V` tries. That is O(n · V) time, at most about 5 million tries here. Besides the new nodes, it takes O(1) space.

This passes. But most tries tell us only that one number failed. With values near a billion, a single pair could take a billion tries.

## Walk the pairs, finding each divisor with Euclid's algorithm

The walk stays the same. Only the search for the number changes.

Look at the rods for 9 and 6. Cut the 6 off the 9, and 3 is left. A piece that fills both 9 and 6 must also fill that 3. And a piece that fills 6 and 3 fills 9, because 9 is 6 + 3.

So 9 and 6 have exactly the same common divisors as 6 and 3. We can swap the pair for a smaller one and lose nothing.

Keep cutting the longer piece with the shorter one until nothing is left over. The picture below does this for both pairs. Watch what is left over, in green, become the next piece that cuts.

<figure data-figure="cut-down"></figure>

This is Euclid's algorithm. In code, what is left of `a` after cutting off `b` is the remainder `a % b`. Replace `a, b` with `b, a % b` until `b` is 0, and `a` is the gcd.

### Why it's correct

Each cut keeps the common divisors of the pair. The last piece cuts the other with nothing left over, so it divides both. Nothing larger can divide it. So it is the greatest common divisor of the last pair, and of the first.

The order of the two values doesn't matter. For 6 and 10, the first cut takes nothing off and the two swap roles.

One cut is not enough. For 10 and 6, the first cut leaves 4, which divides neither. The next leaves 2, the answer.

### Cost

Once the longer rod is the one being cut, every two cuts leave less than half of it. So a pair takes O(log V) cuts, and the whole list takes O(n log V) time. Besides the new nodes, it takes O(1) space.
