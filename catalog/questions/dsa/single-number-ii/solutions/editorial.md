## Count each value by rescanning

A lone value is easy to recognise once you know its count. The hard part is counting without remembering much.

The plainest way remembers nothing. Take each value in turn, go through the whole list, and count its copies. The value with a count of 1 is the answer.

This is correct and uses O(1) space. But every value costs a full pass over the list. For 30,000 values that can reach 900 million comparisons, which is O(n²) time.

## Count in a map

The rescans repeat work. One pass can count everything if we keep the counts in a map, a table from each value to how often it was seen.

The picture below does this for the third example, `nums = [5, 5, 6, 5, 6, 6, 9]`. Watch how many entries the map ends up with.

<figure data-figure="map-counts"></figure>

This takes O(n) time. But the map holds an entry for every different value, about a third of the list, so it is O(n) space. The question allows only a fixed amount of memory.

## Count the bits modulo three

We can't keep a count for each value. But a number is also a row of bits, and there are only 32 of those.

When every other value appears twice, one running number solves this. Fold each value in with exclusive-or, written `^`, which flips a bit wherever the value has a 1. Two copies cancel. The picture below tries that trick on triples.

<figure data-figure="xor-leftover"></figure>

Each bit of `result` only knows whether it was flipped an odd or an even number of times. That is a count modulo 2: the remainder after dividing by 2. Triples need a count modulo 3.

**So count the 1s in each bit position, and keep the remainder after dividing by 3.** Three copies of a value have the same bit in every position. Together they add 3 or 0 to each count, and the remainder ignores both. The picture below takes the same list one column at a time.

<figure data-figure="count-columns"></figure>

In code, `(x >> bit) & 1` reads one bit of `x`. When `ones % 3` is not 0, the answer has a 1 in that position, and `answer |= 1 << bit` puts it there.

### Why it is correct

Look at one position. All the triples together add a multiple of 3 to its count. The lone value adds its own bit, 0 or 1. So the remainder is exactly that bit. Do this for all 32 positions and you have every bit of the lone value.

Order never matters, because a count doesn't depend on it. The code never needs to know which values are triples.

### Two mistakes

Keeping a set runs into the same trouble as exclusive-or. Suppose you add a value when it is new and remove it when it is seen again. The third copy goes back in. On `[2, 2, 2, 3]` the set ends with both 2 and 3, so returning its first item can give 2. The test `set-trap` shows it.

The other mistake is the sign. A negative number is stored in 32 bits with a 1 in the top one, bit 31. That bit counts as -2^31, not 2^31. C++, Java and JavaScript read the finished bits as a signed number for you. Python's integers have no top bit, so its code subtracts 2^32 when bit 31 is set. Without that, `[-1, -1, -1, -2]` returns 4294967294 instead of -2. The test `negative-triple` catches it.

### Cost

There are 32 positions, and each takes one pass over the list. The 32 doesn't grow with the list, so this is O(n) time. Only `ones` and `answer` are kept, so it is O(1) space.
