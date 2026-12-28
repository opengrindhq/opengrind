## Try every row that fits

A pair of blocks can often carry more than one block. You can't tell which one is right until you are higher up the pyramid.

It is tempting to take the first block that fits and keep going. The picture below does that on a small pyramid. Watch the last step, where the choice made at the start turns out to be wrong.

<figure data-figure="first-block"></figure>

So one choice per pair isn't enough. We have to be able to come back and choose again.

Start by grouping the patterns by their first two letters, so that `tops` says which blocks each pair can carry. Then ask one question of a row: can it be built up to a single block?

- A row of one block is finished. The answer is yes.
- For a longer row, take one block for each pair. That makes a row that fits on top. Ask the same question of it.
- If any row on top says yes, so does this one. If none does, or if a pair can carry nothing, the answer is no.

A function that calls itself like this, going up one path and backing out when it fails, is a depth-first search. Python's `product` lists every combination of blocks. The other languages choose for one pair at a time, which gives the same rows.

The picture below runs it on the fourth example. The tree grows downwards: the bottom row of the pyramid is at the top.

<figure data-figure="every-row"></figure>

No pyramid is missed, because a row is given up only after every row that fits on it has failed.

But look at `FBE`. Two different rows lead to it, and the search works on it both times. With more patterns this grows fast. We tried one bottom row of six blocks with 90 patterns and no way up. The search worked on 125,548 rows, and only 1,747 of them were different.

**Cost.** A pair can carry up to 6 blocks, so a row of `n` blocks can have `6^(n-1)` rows on top, each of those `6^(n-2)`, and so on. Multiplied together, that is O(6^(n(n-1)/2)) time in the worst case. The search is at most `n` rows deep and each row has at most `n` letters, so it needs O(n²) space besides the patterns.

## Build row by row, remembering the rows already tried

What can go on top of a row depends only on that row. The rows below it no longer matter. So a row's answer is the same every time it comes up.

Work it out once and keep it, in a map called `memo` from each row to true or false. When a row comes up again, read its answer. Keeping answers like this is called memoization.

The picture below runs the same example. Watch the second `FBE`: it reads its box, and nothing grows under it.

<figure data-figure="memo"></figure>

### Why it's correct

The search tries the same rows as before. The only calls it skips are ones whose answer is already known. Keep the false answers too: they are the ones that save work, because the first true ends the whole search.

One shortcut looks even faster, and is wrong. For each place in the pyramid, it keeps a list of the blocks that could sit there, and never tries whole rows. But two neighbouring blocks share a block below them, and they must agree on what it is. The test `trap-shared-block` has a middle block that must be `A` for one side and `C` for the other. The shortcut returns true, and the answer is false.

### Cost

There are at most `6^(n-1)` different rows of `n - 1` blocks. Each has at most `6^(n-2)` rows on top, and shorter rows add far less. That is under O(6^(2n)) time. For six blocks it is about 10 million rows to try at the very most.

The map holds each different row once, so the space is O(6^n).
