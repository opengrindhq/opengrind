## Compare every pair of starts

A repeated piece can start anywhere, and so can its second copy. The two copies may touch, but they can't share a position.

The plain way is to try every two starts, `i` and a later `j`. Compare the letters from both, one by one, and count how many match. Stop at the first mismatch.

Stop also when the count reaches `j - i`, the distance between the starts. One more letter and the first copy would run into the second.

The picture below runs this on `aaaab`. Watch starts 0 and 1: more letters would match, but copies of 2 letters would overlap.

<figure data-figure="every-start-pair"></figure>

It is correct, because any two copies are some pair of starts. But a string of `n` letters has about `n²` / 2 pairs, and each may compare hundreds of letters. That is O(n³) time and O(1) space. For 1,500 equal letters it is about 280 million comparisons.

Much of that work is repeated. Starts 0 and 2 compare the letters at 1 and 3 as their second pair. Starts 1 and 3 compare the same two letters again.

## Scan each gap

Those two pairs of starts have something in common: both are 2 apart. Call that distance the gap, `d`. Every comparison for a gap is between `s[i]` and `s[i + d]`, so one walk along the string makes each of them once.

The gap also settles the overlap rule. Copies that start `d` apart stay clear of each other exactly when they have at most `d` letters.

So take the gaps one at a time. For each, count the matches in a row, called the run. A match adds 1, and a mismatch sets it back to 0. A run is a repeated piece, but only `d` letters of it can be used: `k = min(run, d)`. Keep the longest `k` and where its copy starts, `i - k + 1`.

The picture below walks the same example. Each gap is one slanted line of cells. Watch gap 1, where the run grows to 3 but only 1 letter counts. Then watch gap 2, where a run of 2 fits exactly.

<figure data-figure="gap-scan"></figure>

### Why nothing is missed

The two copies of the best answer start some distance `d` apart. The walk for that gap compares each letter of one with its partner, and all of them match. So the run is at least as long as the answer when the copies end. The answer is no longer than `d`, so the cap doesn't cut it short.

Nothing false gets in either. Any `k` the walk keeps is a real run of matches, no longer than its gap.

### The traps

Without the cap, the run itself becomes the answer. On `aaab` that returns `aa`, whose copies at 0 and 1 share a position. The answer is `a`.

Don't cap at `d - 1`. Copies may touch, so exactly `d` letters is fine. On `aaaa` the smaller cap returns `a`, but `aa` appears at 0 and 2.

The run must go back to 0 at a mismatch. If it keeps its count, letters that don't match end up inside the piece. On `abaca` that returns `ba`, which appears only once. The answer is `a`.

### The cost

There are `n - 1` gaps, and each walk is at most `n - 1` letters long. Each pair of letters is compared once, so the time is O(n²), about 1.1 million comparisons for 1,500 letters. Only a few numbers are kept, so the space is O(1), apart from the returned piece.
