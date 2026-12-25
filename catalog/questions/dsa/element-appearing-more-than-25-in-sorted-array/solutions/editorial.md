## Count each distinct value

One value fills more than a quarter of the places. The hard part is telling it from a value that fills exactly a quarter, or just less.

The simplest way is to count. Take each distinct value, read the whole array, and count its copies. The first value with a count above `n / 4` is the answer, where `n` is the length.

The picture below does this on the third example. Watch how many places each value costs.

<figure data-figure="count-each"></figure>

This is correct, because the count is exactly what the question asks about. But every distinct value costs a full read. With `d` distinct values, that is O(n · d) time, and O(n) space for the set of values. At 10,000 places with 7,500 distinct values, it can take 75 million reads.

It also never uses the fact that the array is sorted.

## Compare the two ends of each block

In a sorted array, copies of a value sit side by side. Call that stretch the value's run.

The answer has more than `n / 4` copies. So its run fills at least `n / 4 + 1` places, with `n / 4` rounded down. For 8 places that is 3, and for 9 places it is still 3.

Now test each block of that many places. We don't have to read all of a block. If its two ends are equal, sorted order leaves no room for anything different between them.

The picture below tests each block in turn. Watch why each start is ruled out.

<figure data-figure="blocks"></figure>

### Why it's correct

**It never misses the answer.** The answer's run fills at least one whole block, starting at its first copy. We try every start where a block fits, so we reach that one unless we stop earlier.

**It never stops at a wrong value.** Equal ends mean the whole block holds one value. That is more than a quarter of the places, and only one value has that many.

An array of one place works too. The block is then a single place, and its two ends are the same one.

### Two traps

The first trap is a block of `n / 4` places, without the extra one. The picture below tries that on the same array.

<figure data-figure="one-short"></figure>

The second trap is to return the middle value. That is safe only when a value fills more than half of the places. A run just over a quarter can miss the middle, as the next picture shows.

<figure data-figure="middle"></figure>

### Cost

Each block takes one comparison, and there are at most `n` blocks. That is O(n) time. We store only a few numbers, so space is O(1). This is the answer to give first.

A binary search can do better on long arrays, and is a good next step. Take the last place of the first block, then every `n / 4 + 1` places after it. There are at most three such places, and the answer's run must cover one of them. For each value found there, search for its first and last copy, and check the count. That takes O(log n) time.
