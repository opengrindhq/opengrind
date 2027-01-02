## Read the whole string again after every edit

One new letter can join two runs or break the longest one. A **run** here is a stretch of one letter that can't be made longer. So the answer can go up or down after any edit.

The simplest way is to start over each time. Write the letter, read the string from left to right, and count the run being read. When the letter changes, a new run starts. Keep the longest.

The picture below makes four edits to `aabaaccc`. Watch the grey letters: they did not change, yet every edit reads them again.

<figure data-figure="full-read"></figure>

This is correct, because every answer comes from the string as it stands. But 100,000 edits on 100,000 letters make 10 billion reads. That is O(n × k) time for `n` letters and `k` edits. The copy of the string takes O(n) space.

## Recount only the runs near the edit

An edit at position `i` changes one letter. The only runs that can change are the one holding `i` and the ones beside it. That is three runs at most.

So for each edit, take those runs out, write the letter, and put back the runs that are there now. The picture below does this. Watch the white letters: they are in runs the edit never looks at.

<figure data-figure="near-runs"></figure>

### Find a run without walking along it

A run may be 100,000 letters long, so we can't walk to its ends. Instead, keep a list of markers: a 1 at each position where a run starts, and one more 1 just past the end of the string. An edit at `i` can change only the markers at `i` and `i + 1`.

A run goes from one marker to the next. To find them quickly, cut the list into blocks of 256. Each block has a flag that says whether it holds any marker. A search reads its own block, jumps over blocks whose flag is off, then reads one more block.

### Read the longest length

Now we know which lengths came out and which went in. We still need the longest one. One stored best is not enough: once its run breaks, we need the next best.

So keep a count for each length: how many runs have it. Beside the counts keep a max-heap of lengths, a structure that always has its largest item on top. When a length gets its first run, push it.

When a length loses its last run, it may be deep in the heap. Leave it there. Before reading the top, check its count. If the count is 0, throw that top away and check the next. This is called lazy removal.

Watch the second edit below: 5 is on top, but the run of 5 is gone.

<figure data-figure="longest-on-top"></figure>

### Why it's correct

Runs away from the edit keep their letters and both their ends, so their counts stay right. The runs near it are counted again. Every length that has a run is in the heap, because it was pushed with its first run and is removed only when its count is 0. So the first top with a count above 0 is the longest.

Look on both sides of the edit. Forgetting the marker at `i + 1` gives 3 for `aabaa` when the `b` becomes `a`, but the answer is 5.

### Cost

With block size B, each edit takes O(B + n / B) steps to find runs and fix flags. With B = 256 and 100,000 letters, there are about 390 flags. So even a bad edit takes under 10,000 steps, not 100,000.

An edit pushes at most three lengths, and each is thrown away at most once. So the heap costs O(k log n) over all the edits, after O(n) to build everything. The markers, counts and string take O(n) space. The heap can hold old entries from every edit, so the total is O(n + k).

Another standard answer is a segment tree, a tree where each node covers a stretch of the string. Each node keeps the longest run in its stretch and the runs at its two ends. An edit then updates one path of the tree, in O(log n) time.
