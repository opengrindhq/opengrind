## Walk from every start

A run ends where the letter differs. What we don't know is where the longest run begins. And when two are equally long, we need the one further right.

So try every start. From each position, walk right while the letters match the first one. Keep the walk if it is at least as long as the best so far. A later walk then wins a tie.

The picture below does this on `abbcdd`, the fourth example. The grid has a row for each start and a column for each position. Watch green move to the later run when the two tie.

<figure data-figure="every-start"></figure>

It is correct, because the longest run has a first letter, and we try every start. But a long run is walked again from each of its letters. For 100,000 copies of one letter, that is about 5 billion letters read. The time is O(n²) and the extra space is O(1).

## Single pass over the runs

A walk that starts inside a run misses the letters before it. So it is always shorter than the walk from the run's first letter. It can't even tie, and we can skip it.

That leaves one walk for each run. The next run starts exactly where the last one ended, so we never go back. Reading the string once like this is called a single pass, or a linear scan.

Keep `start`, where the current run began. At each position `i`, compare the letter with the one at `start`:

- **Same letter:** the run goes on, and there is nothing to do.
- **Different letter:** the run ends. Its length is `i - start`. Compare it with the best, then set `start` to `i`.

The picture below reads the same string. In the grid, the skipped walks are crossed out.

<figure data-figure="one-pass"></figure>

Only the best run's position and length are kept. The substring is cut out once, at the end.

### Why it is correct

Every run is measured exactly once, when it ends. Runs end in order, from left to right. So a run that ties with the best is always further right, and letting it take over gives the rightmost one.

### The traps

**Keeping only a longer run.** With `>` in place of `>=`, the first of two tied runs stays. The picture below returns `bb` when the answer is `dd`.

<figure data-figure="strict-tie"></figure>

The second example, `aabbaa`, doesn't catch this. The first and last runs are both `aa`, so the wrong run gives the right string. The text `ab` does catch it.

**Forgetting the last run.** No letter comes after the last run, so nothing ends it. On `aabbaa`, this version returns `bb`.

<figure data-figure="last-run-missed"></figure>

Our loop goes one position past the last letter, and treats the end of the string like a different letter. Check `i == n` first, so the code never reads a letter that isn't there.

### Cost

Each position is compared once with the letter at `start`, so the time is O(n). Only a few numbers are kept, so the extra space is O(1), besides the returned string.
