## Add one copy at a time

The word may stand at many positions, but only copies in a row count. Call copies in a row a run. We don't know where the longest run starts, or how many copies it has.

The simplest plan is to try every count. `k` copies need `k × |word|` letters, where `|word|` is the length of the word, so counts that need more letters than `sequence` has can be left out. For each one, join that many copies and search `sequence` for the joined string. Keep the largest count that is found.

That is correct, and with 100 letters it means at most 100 searches. But it goes on searching after the answer is settled.

**`k` copies joined always begin with `k - 1` copies joined.** So if the shorter string is missing, the longer one is missing too. Search for 1 copy, then 2, then 3, and stop at the first miss.

In the picture below, watch the blue letters. They are the row above over again.

<figure data-figure="one-more"></figure>

This skips only the searches after the first miss. When the whole sequence is copies of the word, it saves nothing. Its real gain is short code: one string that grows, and one count.

### Why nothing is missed

The search looks at every position, so a run may start anywhere. When it fails for some count, every larger count fails with it. So the last count that passed is the largest.

Two shortcuts go wrong, and the picture below runs the code on a sequence that breaks both: `cdxcdcd`, with the word `cd`. Counting every position where `cd` stands gives 3. Counting only the run that starts at the first `cd` gives 1. The answer is 2.

<figure data-figure="three-positions"></figure>

If the word is missing, or longer than the sequence, the very first search fails and the answer is 0.

Copies may not share letters. In `aaaaa`, the word `aa` stands at four positions, but only two copies fit end to end. Joining the copies takes care of this.

### Cost

Let `n` be the length of `sequence` and `m` the length of `word`. The counts that pass number at most `n / m`, and one more search fails.

A plain search tries up to `n` positions and compares up to `n` letters at each, which is O(n²). So the total is O(n³ / m) time. With 100 letters that is under 200,000 comparisons, so nothing faster is needed. A linear-time search would make it O(n² / m).

The joined string is never longer than `n + m` letters, so the space is O(n + m).
