## Walk from every start

A stretch ends where the letter differs. That part is easy to see. What we don't know is where the longest stretch begins.

So try every start. From each position, walk right while the letters match the first one. Keep the length of the longest walk.

The picture below does this on `aabbbbcd`. The grid has a row for each start and a column for each position. Look at the four b's: the later walks read them again.

<figure data-figure="every-start"></figure>

It is correct, because the longest stretch has a first letter, and we try every start. But a long stretch is measured again from each of its letters. For 500 copies of one letter, that is about 125,000 letters read. The time is O(n²) and the space is O(1).

## Read each letter once

A walk that starts inside a stretch misses the letters before it. So it is always shorter than the walk from the stretch's first letter, and we can skip it.

That means we never go back. Say the stretch ending at the letter before has length 3. If this letter matches, the stretch ending here has length 4. If it differs, a new stretch starts here, with length 1.

So two numbers are enough. `run` is the length of the stretch that ends at the letter just read. `best` is the largest `run` so far. Reading the string once like this is called a single pass, or a linear scan.

The picture below reads the same string. Watch the `run` row: each number comes from the one before it. In the grid, the skipped walks are crossed out.

<figure data-figure="one-pass"></figure>

### Why nothing is missed

Every stretch has a last letter. When we read that letter, `run` holds the whole length, and we compare it with `best` right then. So the longest stretch is always compared, even when it reaches the end of the string.

A different letter resets `run`, never `best`. The longest stretch may be far behind us, and `best` is the only record of it.

### The traps

**Starting a new stretch at 0.** The letter that ends one stretch is the first letter of the next. So `run` goes back to 1. The picture below uses 0 on `abyyyyyzq` and returns 4 when the answer is 5.

<figure data-figure="zero-restart"></figure>

**Comparing only when the letter differs.** On `dcbaaaaa`, no letter comes after the last a. The five a's are never compared, and this version returns 1.

<figure data-figure="late-compare"></figure>

Our loop compares after every letter, so it needs no extra check at the end.

**Starting `best` at 0.** A string of one letter has nothing to compare, so the loop never runs. `best` must start at 1, the length of that single stretch.

**Counting every copy of a letter.** `aaabaaaa` holds seven a's, but the b splits them. The answer is 4.

### Cost

Each letter after the first is compared once with the letter before it, so the time is O(n). Only `run` and `best` are kept, so the space is O(1).
