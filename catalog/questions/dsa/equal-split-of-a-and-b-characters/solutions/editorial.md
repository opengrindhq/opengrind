## Try every pair of cuts

Both counts must come out right at the same time. A piece can hold the right number of `a` and still have too many `b`. Where the right piece starts is not clear from looking at the text.

What a fair piece holds is clear, though. Alice and Bob get the same of each letter, so Alice gets exactly half of each. Bob then has the other half without any more checking.

The simplest way is to try every pair of cuts. Take the first cut `i` from left to right, and for each one the second cut `j`. Count the letters in the piece, and return the first pair with half of each. This order gives the smallest `i`, then the smallest `j`.

The picture below runs this on `bbbaba`, the third example. Half of its letters is 1 `a` and 2 `b`. Each step fills one cell with the counts of one piece. Watch for the cell with the right `a` count and the wrong `b` count.

<figure data-figure="every-piece"></figure>

It is correct, because it checks pairs in the order the question asks for. But there are about n²/2 pairs, and each one counts its piece letter by letter. That is O(n³) time. Copying out a piece takes O(n) space. For 100,000 letters it is far too slow, because the same letters are counted again and again.

## Look up the matching earlier running count

Walk the text once, and keep two running counts: how many `a` and how many `b` so far. Alice's piece is what was added between her two cuts. So its counts are the counts at `j` minus the counts at `i`.

Turn that around. We know the counts at `j`, and we know the piece must hold half of each total. So the counts at `i` must be the counts at `j` minus those halves. There is no need to try every `i`: we look for the one cut with those counts.

Keep a table from each pair of counts to the cut where it appeared. At each cut `j`, from 0 to `n`:

1. Update the running counts with the letter just before `j`.
2. Subtract half of each total. This gives the counts needed at the first cut.
3. If the table has those counts, the cut stored there is `i`, and `[i, j]` is fair. Keep the smallest pair.
4. Store the counts at `j` in the table.

The picture below runs this on the same text. Each column is one entry of the table: a cut with its two counts. Watch the small sum under it, then find the column that matches its last row.

<figure data-figure="earlier-cut"></figure>

Running counts like these are called prefix sums. The table is a hash map, which finds an entry by its key in constant time on average. The key here is the two counts together.

### Why nothing is missed

Take any fair pair `[i, j]`. When the walk reaches `j`, the cut `i` is already stored, with exactly the counts we look for. No other cut has the same two counts, because every letter raises one of them. So each `j` finds its only partner, and every fair pair is compared.

### Two slips to avoid

Matching only the `a` count finds pieces with the wrong number of `b`. On `aabbbbaa` it returns `[0, 2]`, which is `aa` with no `b` at all. The answer is `[0, 4]`.

The other slip is starting the table empty at cut 1. Cut 0 has counts 0 and 0, and every piece that starts at the front needs it. On `abba` that code misses `[0, 2]` and returns `[2, 4]`.

### Cost

Each cut costs one lookup and one new entry, constant time on average. So this is O(n) time. The table holds `n + 1` entries, so it is O(n) space.

### Using less memory

Half of the `a` and half of the `b` together make half of the text. So every fair piece has exactly `n / 2` letters. We can slide a window of that length along the text, adding the letter that enters and removing the one that leaves. The first window with the right `a` count is the answer, since its length then makes the `b` count right too. That is O(n) time and O(1) space.
