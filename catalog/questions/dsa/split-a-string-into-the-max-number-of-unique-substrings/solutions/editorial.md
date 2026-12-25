## Try every cut, undoing each choice

More pieces means shorter pieces, but short pieces run out. Once `a` is used, no other piece can be `a`.

So it is tempting to go from the left and always take the shortest piece not used yet. The picture below does that on `aaba`. Watch the last letter.

<figure data-figure="shortest-first"></figure>

The early `a` looked free, but the last letter needed it. Cutting `aa`, `b`, `a` gives three pieces. A choice near the front decides what is allowed at the end, and we can't see that when we make it.

So we don't guess. We try every piece that could come first. Whatever is left is the same question on a shorter string, with one more piece in use.

One function does this. `extend(start, pieces)` tries each piece that begins at `start`, shortest first, and skips any that is in use. For the others it does three things:

1. Add the piece to `seen`, the set of pieces in use.
2. Call itself from the end of that piece, with one more piece counted.
3. Remove the piece from `seen`, so the next try starts clean.

When no letters are left, the count is compared with the best so far. Making a choice, following it, then undoing it is called backtracking.

The picture below runs it on the same string. Watch the list of all eight ways. Each one gets its number of pieces, or is crossed out because it would use a piece twice.

<figure data-figure="every-cut"></figure>

### Why nothing is missed

Every way to cut the string has some first piece, and we try them all. The same holds for the second piece, and so on to the end. We skip a piece only when it is in use, and no allowed way can contain it twice.

Three slips break it:

- **Leaving a piece in the set after its branch.** Later branches then skip a piece that nobody holds. On `aaba` that returns 2, but the answer is 3.
- **Stopping at the first way that reaches the end.** On `aaba` that is `a`, `aba`, which has only two pieces.
- **Comparing a piece only with the one before it.** On `abab` that allows `a`, `b`, `a`, `b` and returns 4. The answer is 3.

### Cost

A string of `n` letters has `n - 1` gaps, and each one is cut or not. That makes 2ⁿ⁻¹ ways, or 32,768 for 16 letters. If all the letters differ, no piece is ever skipped, and the search tries 2ⁿ - 1 pieces.

Copying a piece and looking it up reads at most `n` letters. So the time is O(n × 2ⁿ). That grows fast, but 16 letters is small enough.

The space is O(n). The calls go at most `n + 1` deep, and the pieces in use never overlap, so together they hold at most `n` letters.
