## Check every substring

What's hard here: a string of 2,000 letters has about 2 million substrings. Reading each one from its first letter repeats almost all of the work.

Still, start there. To check one substring, read it left to right and look for the letters of `t` in order. If they all turn up, it contains `t`. If not, count it.

The picture below runs this on `s = aabab` and `t = ab`. The grid has a cell for every substring: its row is the start, its column the end. Each step fills one row.

<figure data-figure="every-substring"></figure>

No substring is skipped, so the count is right. But a string of `n` letters has about n²/2 substrings, and reading one takes up to `n` steps. That is O(n³) time, over a billion steps for 2,000 letters. The code copies each substring before reading it, so it takes O(n) space.

Now look along one row. It starts green, and once it turns red it stays red.

## Greedy scan from each start

Two neighbours in a row differ by one letter at the end. So we don't need to read the longer one from the beginning. We can carry on from where the shorter one stopped.

The insight: once the letters read from a start contain `t`, every longer substring from that start contains it too. So one scan settles the whole row, and it can stop the moment `t` is complete.

For each start, keep `matched`, the number of letters of `t` found so far. Read `s` to the right. When the letter is the next one `t` needs, take it. Otherwise skip it.

In the picture below, each step reads one letter and settles one cell. Watch what happens to the rest of the row when `t` is complete.

<figure data-figure="one-scan"></figure>

Taking each letter at the first chance is a greedy choice. It gives the earliest place where `t` can be complete.

That place, `end`, is all we need for the count. A substring from `start` is good when it stops before `end`. The places from `start` to `end - 1` number `end - start`. If `t` is never complete, set `end` to `n`, and the same subtraction counts the whole row.

<figure data-figure="row-sums"></figure>

The rows add 2, 1, 2, 1 and 1, which makes 7.

### Why the first chance is safe

Suppose some other way of finding `t` uses a later copy of a letter. Swap in the first copy. The letters after it are still after it, so the order holds, and nothing finishes later. So no other choice can complete `t` before the scan does.

Every substring has one start, so it sits in one row and is counted at most once.

### Two traps

- **Looking for `t` as one unbroken run.** In `acb`, the letters of `ab` have a gap between them, but they are in order. The answer is 5. Looking for the run `ab` gives 6.
- **Counting the substring that completes `t`.** With `s = abc` and `t = abc`, the whole string must be left out. The answer is 5, not 6.

### Cost

Each start reads at most `n` letters, so this is O(n²) time: about 2 million steps for 2,000 letters. It keeps a few numbers, so it is O(1) space.
