## Check every pair

Any number can be paired with any other, and nothing about one number tells you its best partner. The closest number in value is often a poor choice, and so is the largest.

The simplest way is to try them all. Work out `nums[i] ^ nums[j]` for every pair, including a number with itself, and keep the largest. In code, `^` means XOR.

The picture below does this for `nums = [9, 30, 4, 17]`. Each step fills one cell of the grid.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 200,000 numbers make about 20 billion pairs. That is O(n²) time, which is far too slow, and O(1) space.

## Decide the answer one bit at a time, from the top

Instead of asking which pair is best, ask what the answer looks like. It is a number in binary. We can decide its digits one by one, starting from the highest.

The highest digit comes first because it matters most. A 1 in the 16s place is worth 16. All the places below it add up to only 8 + 4 + 2 + 1 = 15. So if any pair can give a 1 there, the best pair does.

### Testing one digit

To test a digit, we don't need whole numbers. The picture below shows why.

<figure data-figure="prefix"></figure>

The first digits of a number are its prefix. In code, `x >> bit` drops the last `bit` digits and leaves the prefix. Two prefixes XOR to the prefix of the pair's XOR.

So put every number's prefix in a set. Take the answer so far, add a 1 at the end, and call it the candidate. Can two prefixes give it? For a prefix `p`, the partner must be `p ^ candidate`, because XOR undoes itself. One lookup in the set says whether that partner is there.

If any prefix finds its partner, keep the 1. If none does, the digit is 0.

The picture below runs this on the same four numbers. The "wanted" row is the candidate. Watch the orange prefixes, which are the ones that find a partner.

<figure data-figure="top-down"></figure>

### Why nothing is missed

At every place, the answer so far is the largest prefix that some pair can give. A 1 is kept only when a real pair of prefixes gives it, so the answer is never too high. A 0 is written only when no pair can give a 1, so it is never too low.

We also never commit to a pair. At the 8s place two pairs were still possible, and the 2s place left only one.

### Two mistakes

Sorting the numbers and comparing neighbours looks reasonable, but neighbours are often alike in their high digits. On `[9, 30, 4, 17]` it returns 24, from 9 and 17. The answer is 26, from 30 and 4. The test `sorted-neighbours-trap` catches it.

Starting one place too low loses the highest digit. A value up to 2^31 - 1 has 31 digits, so the first `bit` is 30. On `[0, 1073741824]`, a loop that starts at 29 returns 0. The test `top-bit-pair` catches it.

### Cost

There are 31 places. Each one builds a set of prefixes and does at most one lookup per prefix. That is about 31 passes over the list, and the 31 doesn't grow with it. So this is O(n) time. The set holds up to `n` prefixes, so it is O(n) space.

A binary trie, a tree with one level per digit, gives the same O(n) time. Each number walks down it and takes the opposite digit wherever it can. The set version is shorter to write.
