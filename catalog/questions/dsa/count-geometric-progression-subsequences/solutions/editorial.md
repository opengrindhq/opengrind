## Scan both sides of every middle

A triple has three positions, and trying every choice of three is hopeless. For 10,000 numbers that is over 166 billion choices.

Most of that work is wasted, because one number decides the other two. Say the middle value is 4 and the ratio is 2. Then the first must be 4 / 2 = 2, and the last must be 4 × 2 = 8.

So take each position as the middle. Scan everything before it for matching firsts, and everything after it for matching lasts.

How many triples does one middle make? The picture below takes one middle from the last example and lays them out.

<figure data-figure="one-middle"></figure>

Each first goes with each last, because both already fit the middle. So we multiply the two numbers of matches. Adding them is the common slip: on `example-4` it returns 14, not 6.

The next picture runs the whole scan. Blue marks the firsts, orange the lasts. Watch the row of triples under the array fill up.

<figure data-figure="scan-sides"></figure>

Every triple has exactly one middle position, so it is counted once, at that position.

The cost is the scanning. Each of the n middles reads the other n − 1 numbers, so this is O(n²) time. For 10,000 numbers that is about 100 million reads, too slow in Python. The two lists of matches can hold up to n positions, which is O(n) space.

## Count by middle element

The scans find where the matches are, but we only use how many there are. And when the middle moves one place right, just one number changes sides. So keep the counts and update them, instead of counting again.

Use two hash maps, each from a value to how many copies of it there are. A hash map finds a value's entry in about constant time. `left` covers the numbers before the middle, and `right` the numbers after it. At the start, `right` holds the whole array.

For each number `x`:

1. Take `x` out of `right`, since the middle can't be its own last.
2. If `x` divides evenly by `ratio`, multiply `left[x / ratio]` by `right[x * ratio]` and add that to the total.
3. Put `x` into `left`, ready for later middles.

The picture below runs this on the same array. Blue is the entry looked up in `left`, orange the one in `right`. The row of triples comes out the same as before, without a single scan.

<figure data-figure="two-counts"></figure>

### Why it's correct

When `x` is the middle, `left` holds exactly the numbers before it and `right` exactly those after it. So the two lookups give the same counts as the two scans.

The order of the steps matters when the ratio is 1. Then the first, middle and last are all the same value. On `example-2`, four 7s, taking `x` out of `right` only after the lookup returns 10 instead of 4.

The remainder check matters too. In `[2, 5, 10]` with ratio 2, rounding 5 / 2 down gives 2, and `left` has a 2. That would count a triple, but 5 is not twice 2. The test `odd-middle-trap` catches it.

The true count can pass 166 billion, so reduce the total modulo 10^9 + 7 as you add. In C++ and Java, work out `x * ratio` in 64 bits: it can reach 10^13.

### Cost

Filling `right` is one pass and the main loop is another, with two lookups and two updates for each number. That is O(n) time on average. The maps hold at most one entry for each different value, so it is O(n) space.
