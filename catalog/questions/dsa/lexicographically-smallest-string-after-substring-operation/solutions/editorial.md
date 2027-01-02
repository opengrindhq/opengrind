## Try every substring

Stepping a letter back makes it smaller, unless it is an `a`. An `a` turns into `z`, the largest letter. So a run that is too short misses a gain, and one that is too long does harm.

The simplest way is to try every run. For each start and each end, build the changed string and keep the smallest one.

The picture below does this on `aacbad`. Each step takes one start and shows the smallest string that any run from there gives. Watch the three rows that start on an `a`: they all put a `z` in the string.

<figure data-figure="every-run"></figure>

No run is skipped, so the answer is right. But `n` letters have about n²/2 runs, and each one builds a string of `n` letters. That is O(n³) time and O(n) space. With 300,000 letters it would never finish.

## Shift the first run that is not a

Two strings are compared at the first position where they differ. That settles both ends of the run, one after the other.

**Where it starts.** Skip every `a` at the front, since changing one puts a `z` there. The first letter that isn't `a` can go down. A run that starts after it leaves that letter as it was, and loses right there.

**Where it ends.** Each next letter that isn't `a` also gets smaller, so it joins the run. The next `a` would become `z`, so the run ends just before it.

The picture below runs this on `aacbad`. The grid has a cell for every run: the row is its first position, the column its last. Watch each decision cross out the runs that can't win, until one is left.

<figure data-figure="one-run"></figure>

If no `a` follows, the run goes on to the end of the string. Making the best local decision each time, and never going back, is called a greedy choice.

### When every letter is a

Now nothing can go down, but one change is still required. Some `a` has to become `z`. A later difference does less harm, so change only the last letter.

<figure data-figure="only-a"></figure>

### Why it's correct

Every letter before the start is `a`, which is already the smallest. At the start, going down by one is the best a single change can do. After that, each letter in the run goes down by one, and the `a` that ends it stays `a`. So at every position up to there, no other change does better.

The letters after that `a` stay as they were. Reaching them would mean passing through the `a` and turning it into `z`. On `dcab`, a run that goes on to the end returns `cbza`. The right answer is `cbab`.

The other trap is returning the string unchanged when every letter is `a`. On `aaaaaaaa`, the answer is `aaaaaaaz`.

### Cost

One marker finds the start, and the other carries on from there. Neither goes back, so this is O(n) time. The list of letters we change takes O(n) space.
