## Check each start

What's hard here: the words may be joined in any order, and even 10 words have over 3 million orders. We can't build each one and look for it.

But every word has the same length. Call it `k`, and call the number of words `m`. A run is then exactly `m × k` letters long, and it cuts into `m` pieces of `k` letters.

So take each start in turn, cut the next `m × k` letters into pieces, and count them. The stretch is a run exactly when each word is there as many times as it is listed. Counting ignores the order, so no order has to be tried.

The picture below runs this on `s = abcabcabbc`, `words = [ab, bc, ca]`. In the grid, watch which letters turn orange: they have been cut the same way before.

<figure data-figure="every-start"></figure>

It is correct, because no start is skipped. But each start reads all `m` pieces, so the time is O(n × m × k), where `n` is the length of `s`. With 10,000 letters in `s` and words that fill half of it, that is 25 million letters read. The counts hold up to `m` words of `k` letters, so the space is O(m × k).

## Slide a window per offset

The orange letters show the way out. Start 2 cuts `s` in the same places as start 0, because it is one word length further on. The two share every piece but one.

So sort the starts into `k` groups by where they cut: those that begin from offset 0, from offset 1, and so on up to `k - 1`. Within a group, the pieces never change. Only the window over them moves, one piece at a time.

For each offset, walk its pieces from left to right and keep a count of the ones in the window. Three things can happen:

- **The piece is not a word.** No run can hold it, so empty the window and go on after it.
- **The piece is now there too often.** Drop pieces from the left until it fits.
- **The window has `m` pieces.** It is a run, so save its start. Then drop its first piece, and the rest serve the next start.

The picture below runs this on the same text. Each step reads one piece.

<figure data-figure="offsets"></figure>

This is a sliding window that moves a word at a time, with a count of each word inside.

### Why nothing is missed

A full window is always a run. It has `m` pieces, and no word is there more often than listed. The listed counts add up to `m` too, so every one of them must be met exactly.

No start is dropped too soon either. A start goes without being saved for one of two reasons: its stretch holds a piece that is not a word, or it holds one word too many times. Neither can be a run.

### The traps

- **Emptying the window on a repeat.** Only the pieces up to the earlier copy have to go. On `s = cdabcdef`, `words = [ab, cd, ef]`, the second `cd` drops the first one, and `ab` stays. Emptying it all misses the run at 2.
- **Forgetting how many.** On `s = abcdcd`, `words = [ab, ab, cd]`, every piece is a word, but the second `ab` is missing. The answer is empty.
- **Walking only offset 0.** On `s = xabcd`, `words = [ab, cd]`, the one run starts at 1.

### Cost

Each piece enters its window once and leaves it at most once. An offset has about `n / k` pieces, and there are `k` offsets, so about `n` pieces are read in total. Cutting and looking up a piece takes O(k), and so does counting each listed word at the start. The time is O((n + m) × k).

The counts hold at most `m` different words of `k` letters. Besides the answer, the space is O(m × k).
