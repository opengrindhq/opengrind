## Take capped runs from left to right

Counting equal letters is easy. The hard part is knowing when to stop counting, because there are three reasons to stop.

The statement tells us to remove each stretch from the word. We don't need to. Keep a position `i` on the first letter not yet used, and move it right instead. Everything before `i` counts as removed.

### Count one chunk

Call each count with its letter a chunk, such as `3b`. A chunk starts at `i`. Remember the letter there and set the count, `run`, to zero. While the letter at `i` is the same, add one to `run` and move `i` right.

When the letter changes, write the count and the letter. Now `i` is already on the first letter of the next chunk.

The picture below runs this on the second example, one letter per step. Watch the written chunks: they grow only when a chunk ends. The last chunk has no different letter after it. It ends because the word does.

<figure data-figure="count-letters"></figure>

### Stop at nine

A chunk holds at most nine letters. So the loop needs one more check: keep counting only while `run < 9`.

A longer stretch then needs no special code. The chunk stops when it is full, and `i` stays on the next equal letter. That letter starts a new chunk, exactly as a different letter would.

The picture below takes one whole chunk per step on the first example, which starts with ten x's. Watch the tenth one.

<figure data-figure="split-at-nine"></figure>

Writing equal neighbours as a count and a letter is called run-length encoding. Here it has a limit on each count.

### Why it is correct

Each chunk takes letters until the letter changes, the word ends or nine are taken. That is the longest stretch the statement allows. The next chunk starts right where this one stopped, so no letter is skipped or used twice.

The write comes after the counting loop, not inside it. So the last chunk is written like all the others.

### Two mistakes

**No limit.** Without `run < 9`, a stretch of ten becomes one chunk. The picture below shows this version on the first example.

<figure data-figure="no-limit"></figure>

**A limit that is off by one.** Nine letters fit in one chunk, so nine a's give `9a`. A loop that checks `run < 8` gives `8a1a`. A loop that checks `run <= 9` takes a tenth letter, so ten a's give `10a` instead of `9a1a`.

### Cost

There is a loop inside a loop, but `i` never moves back. It passes each of the `n` letters once, so this takes O(n) time.

Each chunk is two characters and uses at least one letter. So the result has at most `2n` characters, which is O(n) space.
