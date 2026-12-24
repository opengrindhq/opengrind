## Try every length

You are asked for a length, but nothing in the list tells you what it is. You can only pick a length and count the pieces it gives.

So start with that count. The picture below cuts the first example's ribbons at length 6. Watch what happens to the boxes left over.

<figure data-figure="one-length"></figure>

Each ribbon gives its length divided by the piece length, rounded down. The rest is thrown away. Add those counts over all the ribbons, and compare the sum with `k`.

Now try every length, from the longest ribbon down, and stop at the first one that gives at least `k` pieces. The picture below does this on the same example. Each length lines up with the box where a first piece that long ends.

<figure data-figure="try-each"></figure>

This is correct, because every longer length was tried first. But a ribbon can be 100,000 long, and each try reads up to 100,000 ribbons. That is up to 10 billion divisions. The time is O(max × n), where `max` is the longest ribbon and `n` is the number of ribbons. The space is O(1).

## Binary search on the length

A longer piece never fits into a ribbon more times than a shorter one. So if one length works, every shorter length works too. If one length gives too few pieces, so does every longer one.

The picture below shows the count at every length. Watch where the columns first fall below the top of the orange band.

<figure data-figure="one-block"></figure>

The lengths split once, into enough and too few, and we want the last one with enough. We don't need all those columns. One count in the middle settles a whole side.

Keep two lengths, `lo` and `hi`, with the answer always between them. Start `hi` at the longest ribbon, since no piece can be longer. Start `lo` at 0, which means no length has worked yet. Then count the pieces at the middle length, `mid`.

- If `mid` gives enough, no shorter length is the longest. Move `lo` onto `mid`, which may be the answer.
- If `mid` gives too few, so does every longer length. Move `hi` to `mid - 1`.

Stop when `lo` and `hi` meet. The crossed-out lengths below never need another look.

<figure data-figure="halve-lengths"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A length is crossed out for one of two reasons. It gives too few pieces, or a longer length also works. The longest length that works is neither, so it is never crossed out.

`mid` is rounded up, so it is always above `lo`. Then each count shrinks the range, even when only two lengths are left. Rounded down, `mid` could equal `lo`, and moving `lo` onto it would change nothing. The loop would never end.

### When no length works

Sometimes even length 1 gives too few pieces. The picture below runs `one-piece-short`, where two ribbons hold 7 units and we want 8 pieces.

<figure data-figure="none-works"></figure>

A search that starts `lo` at 1 returns 1 here without ever testing it. Starting at 0 gives the right answer with no extra check.

### Cost

Each count reads all `n` ribbons, and each count halves the range. A range of 100,000 lengths needs about 17 counts. That is O(n log max) time. Only a few numbers are kept, so the space is O(1).

Keep the count in 64 bits in C++ and Java. With 30,000 ribbons of 100,000, length 1 gives 3 billion pieces, more than 32 bits can hold.
