## Extend from every start

A run of equal letters hides many uniform substrings. Three equal letters in a row hold six: three of length 1, two of length 2 and one of length 3.

First, the simple way. Pick a starting letter and walk right while the letters stay the same. Each letter we read ends one more uniform substring. When the letter changes, stop, because every longer substring from this start holds that change too.

The picture below runs this on `mmmpppqq`. The grid has a cell for every substring: its row is where it starts, its column is where it ends. Each step settles one row.

<figure data-figure="every-start"></figure>

The answer is 15. It is correct because every start is tried, and each walk counts every uniform substring from its start.

But look at the letters each walk reads. The first three steps read the last `m` three times. A string of 100,000 equal letters takes about 5 billion reads. This is O(n²) time and O(1) space, which is too slow.

## Count by where they end

Count the substrings by their last letter instead of their first. How many uniform substrings end at one particular letter?

**It matches the letter before.** Take each uniform substring that ended one letter back. This letter makes it one longer, and it stays uniform. The letter alone is one more. So the count is one more than it was at the letter before.

**It differs from the letter before.** No uniform substring can reach back across the change. Only the letter alone is left, so the count is 1.

One comparison gives the count, so we never walk back along the run. The picture below reads the same string. Watch the blue cells: each one gains a green cell beside it, and the letter alone adds one below.

<figure data-figure="by-last-letter"></figure>

### Why nothing is missed

Every substring has exactly one last letter, so it sits in exactly one column. Each column adds its uniform substrings and nothing else. So none is missed and none is counted twice.

When the letter changes, the count goes back to 1, not 0, because a single letter is uniform. Going back to 0 would make `tomato` return 0 instead of 6.

### Adding the length is not enough

It is tempting to find each run and add its length. The picture below shows what that leaves out.

<figure data-figure="length-only"></figure>

The length covers only the substrings that start at the first letter of the run. On `aa` it gives 2, and the answer is 3.

A run of `k` letters really holds `1 + 2 + ... + k` uniform substrings, which is `k × (k + 1) / 2`. Adding that for each run also works. It takes the same time as counting at each letter, but remember the last run, which ends because the string does.

### Cost

Each letter is read once with constant work, so this takes O(n) time. We keep only the count and the total, so it takes O(1) space.

With 100,000 equal letters the full count is 5,000,050,000, too big for a 32-bit integer. Taking the total modulo 1,000,000,007 after each addition keeps it small.
