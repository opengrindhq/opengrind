## Try every size

It's easy to check whether every child can get 3 candies. It's hard to see that 3 is the right number to check. Nothing in the piles tells you.

Your first guess may be to share all the candy evenly. The first example has 21 candies for 5 children, which is 4 each with one left over. The picture below cuts the piles into shares of 4. Watch the boxes that stay plain.

<figure data-figure="one-size"></figure>

A pile gives its candies divided by the size, rounded down. The rest is wasted, because two piles can't be joined. So a size works when these counts, added over all the piles, reach `k`.

Now try every size, from the largest pile down. Stop at the first one that gives at least `k` shares. The picture below does this on the same piles.

<figure data-figure="try-each"></figure>

This is correct, because every larger size was tried first. But a pile can hold 10 million candies, and each count reads up to 100,000 piles. That is up to a trillion divisions. The time is O(max × n), where `max` is the largest pile and `n` is the number of piles. The space is O(1).

## Binary search on the size

A bigger share never fits into a pile more times than a smaller one. So if one size feeds everyone, every smaller size does too. If one size gives too few shares, so does every larger one.

The picture below shows the count at every size. Watch where the columns first fall below the top of the orange band.

<figure data-figure="one-block"></figure>

The sizes split once, into enough and too few. We want the last one with enough. One count in the middle settles a whole side, so we don't need all those columns.

Keep two sizes, `lo` and `hi`, with the answer always between them. Start `hi` at the largest pile. Start `lo` at 0, which means no size has worked yet. Then count the shares at the middle size, `mid`.

- If `mid` gives enough, no smaller size is the largest. Move `lo` onto `mid`, which may be the answer.
- If `mid` gives too few, so does every larger size. Move `hi` to `mid - 1`.

Stop when `lo` and `hi` meet. The picture below needs four counts, where the walk from the top needed eight.

<figure data-figure="halve-sizes"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A size is crossed out for one of two reasons. It gives too few shares, or a larger size also works. The largest size that works is neither, so it is never crossed out.

`mid` is rounded up, so it is always above `lo`. That matters when two sizes are left. Rounded down, `mid` would equal `lo`, and moving `lo` onto it would change nothing. The loop would never end.

### When no size works

Sometimes there are fewer candies than children. The picture below has two piles of 3 and 7 children.

<figure data-figure="none-works"></figure>

A search that starts `lo` at 1 returns 1 here without ever testing it. Starting at 0 gives the right answer with no extra check.

### Cost

Each count reads all `n` piles, and each count halves the range. A range of 10 million sizes needs about 24 counts. That is O(n log max) time. Only a few numbers are kept, so the space is O(1).

In C++ and Java, keep the count in 64 bits. With 100,000 piles of 10 million, a share of 3 candies already gives over 300 billion shares. A 32-bit integer stops near 2 billion.
