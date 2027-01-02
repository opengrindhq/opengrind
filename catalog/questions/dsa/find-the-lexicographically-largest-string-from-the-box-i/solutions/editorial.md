## Try every piece and check that the friends still fit

Listing every way to cut a word is hopeless. A word of 5,000 letters has more ways than we could ever count through. But the answer is a single piece, and there are far fewer of those.

So skip the cuts and try each piece directly: every first letter with every last letter. For each one, ask whether the other friends can share what is left.

- Every other friend needs at least one letter, so enough letters must be left over.
- Letters on a side can't be thrown away. If there are letters before the piece, some friend takes them. The same goes for the letters after it.

If both hold, the piece is in the box. Keep the largest.

The picture below runs this on `banana` with four friends. Each row of the grid holds the pieces that start on one letter. Watch the crossed-out ones: they leave fewer than three letters for the other three friends.

<figure data-figure="every-piece"></figure>

This is correct, because every piece that could be in the box is tried. The cost is the problem. There are about `n²/2` pieces, and comparing two of them can read up to `n` letters. That is O(n³) time. The pieces being compared take O(n) space.

## Take the largest slice of the longest allowed length

Look along one row of that grid: `n`, `na`, `nan`. Each piece is the start of the next one. In dictionary order, the start of a longer string is smaller. So only the longest piece in each row can win.

How long can it be? The other friends need at least one letter each, which is `num_friends - 1` letters. That leaves `n - num_friends + 1` for one piece. Near the end of the word there are fewer letters than that, so the piece stops where the word does.

The picture below runs this on the same word. Each step takes one piece per row, in blue, and compares it with the best so far. The grey pieces are the ones we no longer look at.

<figure data-figure="longest-only"></figure>

Six comparisons replace the fifteen that the first approach made. Moving a stretch of fixed length along the word like this is called a fixed-size sliding window. Here it also shrinks at the end.

### Why nothing is missed

Every piece in the box starts somewhere, and it is no longer than the limit. So it is either the piece we take from that start, or the beginning of it. Either way, ours is at least as large.

Ours can also really be cut, as long as there are two friends or more. A full-length piece leaves exactly one letter for each other friend. A piece that stops at the end of the word has at least that many letters before it.

### The traps

With one friend, the only piece is the whole word. Shorter pieces from later starts were never cut, so return the word at once. Without that check, `ab` with one friend gives `b` instead of `ab`.

Returning the largest suffix, the largest string that runs to the end of the word, is wrong too. It forgets the other friends. On `bab` with two friends it returns `bab`, which leaves nothing for the second friend. The answer is `ba`.

Don't skip the short pieces near the end. In `abcde` with two friends, the answer is the single letter `e`. The first letters decide before length does.

### Cost

There are `n` starts. Cutting and comparing a piece reads at most `n` letters, so this is O(n²) time. For 5,000 letters that is at most 25 million steps. We hold two pieces at a time, so it is O(n) space.
