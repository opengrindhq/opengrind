## Recount every piece

All the pieces must agree on one number, but nobody tells us which number. Listing every cut is hopeless. Each gap between letters is cut or not, so 2,000 letters give 2^1999 cuts.

So fix the number first. Say every piece must have exactly `d` distinct characters, and count only those cuts. Then do the same for each `d` from 1 to 26, and add up the results. No cut is counted twice, because its pieces share only one number.

For a fixed `d`, look at the last piece. If it starts at position `j`, the first `j` letters are in front of it. Any valid cut of those letters, followed by this piece, is a valid cut. So let `f[i]` be the number of valid cuts of the first `i` letters. It adds up `f[j]` for every `j` where the piece from `j` to `i` has `d` distinct characters. An empty front counts as one way, so `f[0] = 1`.

The picture below runs this on `abab` for one value, `d = 2`. Watch the piece in the brace, and the box for the letters in front of it.

<figure data-figure="fixed-count"></figure>

That run finds 2 cuts: `abab` and `ab | ab`. The run for `d = 1` finds one more, `a | b | a | b`. Larger values find none, so the answer is 3.

It is correct, but slow. It counts the letters of every piece from scratch, and does it all again for each `d`. That is O(26 n³) time and O(n) space.

## One table per distinct count

A piece has one distinct count. Counting it 26 times is waste, and so is starting from scratch.

Let the last piece grow to the left, one letter at a time. A letter the piece already has changes nothing. A new letter adds one. So one check per letter keeps the count right.

That count also says which `d` the piece belongs to. So keep the boxes for all 26 values of `d` together, as `ways[d][i]`. Each last piece adds to one row only:

`ways[distinct][i] += ways[distinct][j]`

The picture below walks `abab` again. Watch the brace grow, and the two tinted boxes change rows when a new letter joins. The orange box is the front of the string, and its value is added to the purple one.

<figure data-figure="every-count"></figure>

The last column holds 1 and 2, so the answer is 3. Filling answers for longer and longer prefixes from shorter ones is called dynamic programming.

### Why nothing is missed

Every valid cut has exactly one last piece and one shared number. The walk tries every start for that piece, and finds its number. The boxes it reads are for fewer letters, so they are already final.

One tempting shortcut fixes `d` as the distinct count of the whole string. On `aab` that is 2, and only the whole string fits. It misses `aa | b` and `a | a | b`, where every piece has 1. The answer is 3.

Two details are easy to lose:

- `ways[d][0]` must be 1 for every `d`. With 0 there, every sum is 0.
- Take the remainder after every addition. The true count grows exponentially.

### Cost

There are about `n² / 2` pairs of start and end, 2 million for 2,000 letters. Each takes constant work, and adding up the last column takes 26 more steps. So this is O(n²) time. The grid has 27 rows, so it needs O(26 n) space.
