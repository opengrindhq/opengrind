An AND only loses bits. A bit survives only if every value you picked has it, and one bad value can clear it. So the largest values don't always make the best pick.

## Try every pick

The simplest way is to try them all. For each choice of `k` positions, work out the AND. Remember the largest one, and how many picks gave it. When a larger AND turns up, the count starts again at 1.

The picture below does this for `nums = [10, 7, 14, 12, 13]` with `k = 2`. Every pair has a cell in the grid. Watch the count go back to 1 each time the largest AND grows.

<figure data-figure="every-pick"></figure>

It is correct, because no pick is skipped. The trouble is how many there are.

### Cost

There are C(n, k) ways to pick `k` of `n` values, and each AND reads `k` values. That is O(k · C(n, k)) time and O(k) space. For 100,000 values and `k = 2` that is already about 5 billion pairs, and a larger `k` is far worse.

## Top bit down, keep what K values share

Don't look for the best pick. Ask which bits the best AND can have.

**A bit is worth more than all the bits below it together:** 8 is more than 4 + 2 + 1. So an AND with the 8 beats every AND without it. If at least `k` values have the 8, the answer has it too.

That settles more than one bit. Any value without the 8 would clear it, so that value can't be in a best pick. Cross it out, then ask the same question about the next bit, using only the values still in.

The picture below runs this on the same example. When a value goes, watch its pairs go with it.

<figure data-figure="keep-from-the-top"></figure>

Brute force worked out all ten pairs. Here the seven bad ones are ruled out without computing any of them.

The code never deletes a value. It keeps `ans`, the bits kept so far, and adds the next bit to get `cand`. A value is still in and has the new bit exactly when it has every bit of `cand`, which is the test `(x & cand) == cand`.

Settling each bit for good like this makes it a greedy algorithm.

### Why nothing is missed

A bit is kept only when `k` values have it along with every bit kept before. Picking those values gives a larger AND than any pick without the bit. A bit is lost only when fewer than `k` values still in have it. Then no pick can have it and also keep the higher bits.

The trap is to judge each bit on all the values. On `nums = [4, 1, 5]` with `k = 2`, two values have the 4 and two have the 1. That suggests 5, but only one value has both bits. The right answer is 4.

### Counting the picks

Let `m` be the number of values that contain every bit of `ans`. Any `k` of them give exactly `ans`, since a larger AND would have been found. A pick with any other value loses a bit. So the count is the number of ways to pick `k` of `m`, written C(m, k).

To work it out, fill the places of a pick one by one, then divide by the number of orders. The picture below does this for the three values left.

<figure data-figure="count-picks"></figure>

These products get huge, so the code keeps only their remainders modulo 1000000007. Remainders can't be divided in the normal way. Instead, we multiply by the number that undoes the division, called the modular inverse.

Take a small case, modulo 7. Since 2 × 4 = 8 leaves remainder 1, multiplying by 4 undoes a doubling. So 6 ÷ 2 becomes 6 × 4 = 24, which leaves 3.

For a prime `MOD`, the inverse of `den` is `den` to the power `MOD - 2`. This is Fermat's little theorem. Squaring over and over gets there in about 30 rounds.

### Cost

There are 31 bits, and each one takes a pass over the values. That is O(31 · n) time, about 3 million checks for 100,000 values. Counting the picks adds one loop of `k` steps. Only a few numbers are stored, so it is O(1) space.
