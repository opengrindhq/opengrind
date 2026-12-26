## Try every original array

An entry of `derived` never tells you a bit. It only says whether two neighbours match. So the `original` is still hidden, and it isn't clear where to start.

The plain way is to guess. Take every array of `n` bits in turn. Work out the entries it gives, pairing the last bit with the first, and compare them with `derived`. If one array gives them all, the answer is true. If none does, it is false.

The picture below does this for the first example, `derived = [1, 0, 0, 1]`.

<figure data-figure="every-original"></figure>

### Cost

There are 2^n arrays of `n` bits, and each one takes `n` steps to check. That is O(n · 2^n) time. Every extra bit doubles the work, so even 40 bits means a trillion arrays, and this question allows 100,000. The array being tried takes O(n) space.

## Walk the ring once

Most of those guesses are wasted, because the bits are not free. Suppose you know one bit. The entry beside it says whether the next bit matches it or differs, so you know the next bit too. That is one XOR: the bit you know ^ the entry.

So the first bit decides all the others. Suppose it is 0 and walk round the ring. One variable, `total`, holds the bit you are on, and `total ^= entry` moves it to the next. The closing entry, the last one, leads back to the first bit. There, `total` must be 0 again, because that is the bit you left.

The picture below walks the first example. Watch what the closing entry gives.

<figure data-figure="ring-closes"></figure>

### Why it's correct

If `total` ends at 0, the bits on the walk satisfy every entry, so they are an `original`. The answer is true.

If it ends at 1, no array starting with 0 can work, because each bit on the walk was the only one that fits. Starting with 1 doesn't help. It flips every bit, so neighbours that matched still match, and the walk again ends on the opposite of its first bit. The answer is false.

A ring of one bit is the shortest case. Its only entry is the closing one, and it compares the bit with itself. So `[0]` is true and `[1]` is false, with no special case in the code.

There is a second way to see it. Each bit of `original` goes into exactly two entries. XOR all the entries together and every bit meets its own copy, which cancels it. So entries that come from a real `original` always give 0.

### Two mistakes

The first is to fill in every bit and return true. The bits can always be filled in, so this returns true for every input. The picture below shows `derived = [1, 0, 0]`, the test `odd-ones-trap`. Everything fits until the closing entry.

<figure data-figure="ring-fails"></figure>

The second is to count the zeros and return true when there is an even number of them. A 0 leaves `total` alone, and only a 1 flips it. So the ones decide: an even number of flips brings `total` back to 0. The test `odd-zeros-trap`, `[0, 1, 1, 0, 0, 1, 1]`, has three zeros and four ones. The answer is true, but counting zeros says false.

### Cost

Each entry is used once, so the time is O(n). Only `total` is kept, so the space is O(1). The bits themselves are never stored.
