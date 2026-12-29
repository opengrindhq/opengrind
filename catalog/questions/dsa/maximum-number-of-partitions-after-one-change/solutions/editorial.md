## Try every change

Cutting the string is easy. Knowing which letter to change is not, because one change can move every cut after it.

The simplest way is to try them all. Count the pieces of `s` as it is. Then, for each index and each other letter, put that letter in and count again from the start.

The picture below does this for one index of the first example.

<figure data-figure="every-letter"></figure>

It is correct, because no change is skipped. But each index has 25 other letters, and each count reads up to `n` letters. That is O(26 · n²) time and O(n) space for the changed string. For 10,000 letters it is about 2.5 billion steps.

## Next-occurrence tables with one pass

Look at what the change to `e` really did.

<figure data-figure="three-parts"></figure>

Every changed string has these three parts: the finished pieces before the change, the piece that holds it, and the rest. The first and last parts come from `s` itself. So count both once, and work out only one cut for each change.

### Finding a cut without reading letters

A piece ends where letter number `k + 1` first comes. To find that place, keep a table `nxt`. For every index, it says where each letter comes next.

<figure data-figure="next-letter"></figure>

Sort a column and you have the order in which new letters arrive. With `k = 2`, the third smallest entry is the cut. That gives `fresh[i]`, the number of pieces when one starts at index `i` and nothing changes.

<figure data-figure="from-here"></figure>

### Changing each index

Now walk `s` from left to right. Keep the letters of the open piece as bits of one number, a bitmask, and count the pieces done before it. At each index, the changed letter does one of two things:

- **It takes a place.** A letter new to the piece uses one of the `k` places, so the cut comes one new letter sooner.
- **It takes no extra place.** The piece already holds it, or will meet it before the cut anyway. The cut comes one new letter later.

If the piece is full and lacks the letter, the letter starts the next piece. The same two cases then hold for that piece.

Either way the cut comes from a sorted column, and `fresh` counts the rest. Watch the green piece and the count looked up where it ends.

<figure data-figure="change-walk"></figure>

The gain comes at indexes 2 and 4, where the open piece is full. A new letter there cuts it short and starts another.

### Why it's correct

Cuts are made from left to right, so a change can't affect the pieces finished before it. After the cut that ends the changed piece, the letters are those of `s` and a new piece starts. That is exactly what `fresh` counts. So each total is the true count, and every letter is tried at every index.

One trap is to change only the letters that start a piece. On `s = "xxxxx"` with `k = 1`, that gives 2. Changing the middle `x` gives 3, because the change stands alone between two runs.

### Cost

Each index copies 26 entries, sorts at most two lists of about 26, and tries 26 letters. That is O(n · 26 · log 26) time, which grows in step with `n`. The table takes O(26 · n) space.
