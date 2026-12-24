## Search every string the moves can reach

A move changes only two neighbouring characters, so it is easy to make one. The hard part is knowing which moves lead to `result`.

The simplest way is to try them all. Begin with `start`. Make every allowed swap, and note each new string. Then do the same from each of those strings. If `result` turns up, the answer is `true`. If no new string is left to try, it is `false`.

The picture below runs this on the fourth example. Each row is one string found so far. When the search ends, read down the rows and look only at the `L` and `R` letters.

<figure data-figure="search"></figure>

It is correct, because every string the moves can reach is tried. But there are too many of them. Ten `R`s, then ten `X`s, can already become 184,756 different strings.

In general there can be about 2^n strings. Each has up to `n` swaps, and each swap copies `n` characters. That is O(2^n × n²) time and O(2^n × n) space in the worst case. We need a way to judge `result` without making the moves.

## Match the letters in order

Every row of that search has the same letters in the same order. A move swaps a letter with an `X`, never with another letter. So no two letters ever pass each other.

That tells us where each letter must go. The first letter of `start` must become the first letter of `result`, the second must become the second, and so on. Then each pair needs two checks:

1. The two letters are the same.
2. The letter can travel that way. An `L` moves only left, so its place in `result` can't be further right. An `R` moves only right, so its place can't be further left.

Keep one position in each string. Move both forward past the `X`s, check the pair they land on, then step both on. Two positions that walk like this are called two pointers.

The picture below does this on the same example. Watch the lines: they lean left or right, but they never cross.

<figure data-figure="pairs"></figure>

### When a pair fails

In `XLXR` and `XLRX` the letters match, but the `R` would have to go left. The picture below shows its line leaning the wrong way.

<figure data-figure="wrong-way"></figure>

In `LRXLX` and `LXLXR` the second letters differ. Counting letters would miss this, because both strings hold two `L`s and one `R`.

<figure data-figure="wrong-order"></figure>

One string can also run out of letters first. In `LXXX` and `LXXR`, the `R` has no partner, so the answer is `false`. When either string runs out, check that the other has run out too.

### Why passing pairs are enough

The checks are clearly needed. They are also enough, because we can always make the moves in a safe order:

- First slide each `L` to its place, starting with the leftmost `L`.
- Then slide each `R` to its place, starting with the rightmost `R`.

The places in `result` are in the same order as the letters. So when a letter's turn comes, only `X`s lie between it and its place.

### Cost

Each position only moves forward, at most `n` places. That is O(n) time. We store two positions and one letter, so it is O(1) space.
