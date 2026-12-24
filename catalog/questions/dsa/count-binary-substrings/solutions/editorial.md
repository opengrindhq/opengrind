## Check every substring

"1001" has two zeros and two ones, yet it doesn't count, because its ones are in two places. So equal counts are not enough. The digits must also be grouped.

A balanced substring therefore has one shape. Its first half is all one digit, and its second half is all the other. The simplest way is to try every substring of even length and check that shape.

The picture below does this on `s = "100110"`. The grid has a cell for every substring: the row is where it starts and the column where it ends.

<figure data-figure="every-substring"></figure>

It is correct, because no substring of even length is skipped, and an odd length can't be balanced. But a string of 100,000 digits has 2.5 billion of them. There are O(n²) substrings, and each takes up to O(n) time to build and compare. That is O(n³) time and O(n) space, which is far too slow.

## Count the blocks and pair the neighbours

Every balanced substring changes digit exactly once, at its middle. So instead of trying every start and end, look only at the places where the digit changes.

Call a stretch of equal digits, as long as it can be, a block. The picture below takes one such change, between a block of five ones and a block of two zeros. Step through it and watch which side runs out first.

<figure data-figure="one-boundary"></figure>

A balanced substring takes the same number of digits from each side of the change. It can take one from each, then two, until the shorter block runs out. So each pair of neighbouring blocks gives as many balanced substrings as the shorter block is long.

We need only two lengths at a time. `cur` is the length of the block being read, and `prev` is the length of the block before it. When a block ends, add the smaller of the two to the total. Then `cur` becomes `prev`, and a new block starts.

The picture below runs this on the same string as before. Watch the grid: the same four cells turn green, and the others are never checked.

<figure data-figure="block-by-block"></figure>

### Why it is exact

Each balanced substring has one change of digit, so it is counted there and nowhere else. It can't reach past the two blocks at that change, because it would then change digit a second time.

That is also why only neighbours are matched. On `"0110"`, matching the first zero with the last one gives 3, but the answer is 2. Using the longer block goes wrong too. On `"00011"` it gives 3, but there are only two ones to share out, so the answer is 2.

The last block needs care. No different digit comes after it, so the code must also treat the end of the string as the end of a block.

### Cost

The loop reads each digit once and does constant work on it, so this is O(n) time. Only two lengths and the total are kept, so it is O(1) space. Measuring lengths of equal stretches like this is called run-length grouping.
