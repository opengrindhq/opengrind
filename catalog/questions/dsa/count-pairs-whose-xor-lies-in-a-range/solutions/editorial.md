## Check every pair

XOR jumps around. Two numbers that are close can have a large XOR, and two far apart can have a small one. So sorting the list doesn't bring the nice pairs together.

The simplest way is to try them all. Work out `nums[i] ^ nums[j]` for every pair, and count the ones from `low` to `high`. In code, `^` means XOR.

The picture below does this for `nums = [3, 6, 5, 2]`, with `low = 2` and `high = 5`. Each step fills one cell of the grid.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 20,000 numbers make about 200 million pairs. That is O(n²) time, which is too slow, and O(1) space. We need to count many pairs at once.

## Count the pairs below a bound, one digit at a time

A range has two ends, and watching both is awkward. So split it. Count the pairs whose XOR is below `high + 1`, then take away the pairs whose XOR is below `low`.

<figure data-figure="two-bounds"></figure>

Now we need one skill: counting the pairs whose XOR is below a bound.

### When is an XOR below the bound?

Write both in binary and compare them from the left. At the first digit where they differ, the smaller number has the 0. So the XOR is below the bound when the bound has a 1 there and the XOR has a 0. The digits after it don't matter.

Take the bound 6, which is `110`. An XOR below it starts with `0`, or it starts with `10`. Each 1 in the bound gives one such start.

### Counting the pairs with a given start

The first digits of an XOR come only from the first digits of the two numbers. So drop the later digits with a right shift, `v >> b`, and count how many numbers share each result. Call each result a group.

If the XOR must start with `want`, a number in group `g` needs a partner in group `g ^ want`. That gives two cases:

- When `want` is 0, both numbers are in the same group. A group of `c` numbers has `c × (c - 1) / 2` pairs.
- Otherwise the two groups differ. Multiply their sizes. The loop meets each pair of groups from both sides, so halve the sum.

The picture below counts below 6, then below 2. Watch the orange digit of the bound, and the columns that turn blue below it.

<figure data-figure="count-below"></figure>

### Why nothing is missed or counted twice

Every XOR below the bound differs from it somewhere, and has exactly one first place where it does. So each pair is counted at that one digit and no other. An XOR equal to the bound never differs, so it is never counted. That is why the upper bound must be `high + 1`.

### Two mistakes

Using `high` in place of `high + 1` loses every pair whose XOR is exactly `high`. On `[2, 3, 6]` with `low = 1` and `high = 5` it returns 2. The answer is 3. The test `trap-exact-high` catches it.

Counting at a digit where the bound has a 0 adds XORs that are above the bound. On the test `example-2` that mistake returns 3, and the answer is 1.

### Cost

Let `V` be the largest value or bound. It has about log V binary digits, at most 15 here. Each 1 among them takes one pass over the list and one over the groups. So this is O(n log V) time. The groups of one digit are dropped before the next, so it is O(n) space.

A binary trie, a tree with one level per digit, can count the same pairs in the same time. Each node stores how many numbers pass through it. Counting groups is shorter to write.
