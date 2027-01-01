## Check every substring

It is easy to tell whether one substring is alphabetical. The hard part is that there are so many substrings, and the longest good one could start anywhere.

The simplest way is to check them all. Pick a start, then try every end from there. For each substring, compare every letter with the one before it. Keep the longest that passes.

The picture below does this on `cdxyza`. The grid has a cell for every substring: its row is the start, and its column is the end. Each step fills one row. Watch `y` and `z`: every earlier start goes over them again.

<figure data-figure="every-substring"></figure>

This is correct, because no substring is skipped. But a string of 100,000 letters has about 5 billion substrings. Copying and checking one of them can take up to `n` steps. So the time is O(n³), and each copy takes O(n) space. That is far too slow.

## Scan once and keep the length of the current stretch

The brute force asks about each substring separately. Ask about one letter instead: how long is the longest stretch that ends here?

Only the letter before it matters. There are two cases:

- **The letter is exactly one step after the one before.** Then every stretch ending at that earlier letter grows by one. So the longest one grows by one too.
- **It is any other letter.** Then no alphabetical substring can hold both letters. The stretch starts again here, with a length of 1.

So one number is enough. Call it `run`, the length of the longest stretch ending at the current letter. After each letter, `best` keeps the largest `run` seen so far.

The picture below runs this on the same string. Now each step moves one column to the right. Watch what happens at `x` and at the last `a`: one comparison crosses out every substring that reaches across the break.

<figure data-figure="one-scan"></figure>

At the end, every cell is blue, green or crossed out, just as before. The brute force checked all 21 substrings. The scan made only five comparisons.

### Why nothing is missed

Every alphabetical substring ends at some letter, and `run` is the longest one ending there. We compare `run` with `best` at every letter, so the longest of all is always counted.

Two details decide whether the code is right:

- **The step must be exactly 1.** Counting any later letter fails on `acegikmoqsuwy`. Every letter rises there, but each one skips a letter, so the answer is 1, not 13.
- **A broken stretch goes back to 1, not 0.** The letter that broke the old stretch is the first letter of the new one.

The end of the alphabet needs no special case. From `z` to `a` the step is −25, which is not 1, so the stretch breaks by itself.

This can also be seen as a sliding window: a range of letters whose right end moves on every step. Its left end jumps to the current letter when the stretch breaks.

### Cost

Each letter is compared once with the letter before it, so the time is O(n). We store only `run`, `best` and the current step, so the space is O(1).
