## Step through the text by the stride

Cutting out one chunk is easy. The hard part is two small questions: where does the next chunk start, and when do we stop?

Take the text `playground` with size 5 and overlap 2. The first chunk is `playg`. The next one must repeat its last 2 letters, `yg`, so it can't start where the first one ended. It starts 2 places earlier.

That is `size - overlap` places after the first chunk's start, here 5 − 2 = 3. **The distance between two starts is always the same,** so we never have to look back at the chunk before. This fixed distance is called the stride. The code calls it `step`.

The picture below walks this example, one chunk for each step. Each chunk sits under the letters it was cut from. Watch the orange letters: they are the overlap, and they appear in two rows.

<figure data-figure="walk"></figure>

This is a sliding window: a stretch of fixed length that moves along the text. In most questions it moves one place at a time. Here it moves by the stride.

### When to stop

Stop as soon as a chunk reaches the end of the text, when `start + size` is at least the length. The last chunk may be cut short, as `ound` is.

A tempting loop goes on while `start` is inside the text. The picture below runs it on the same example. The first three chunks are right, so watch what happens after `ound`.

<figure data-figure="one-too-many"></figure>

The extra chunk `d` is made only of overlap. The loop is easy to trust, because it gives the right answer whenever the overlap is 0.

### Why it's correct

The stride is never longer than a chunk, so no letter is skipped between two chunks. We cut another chunk only when the last one stopped before the end. So each new chunk holds at least one letter no earlier chunk had.

Two short texts need care:

- **An empty text** has no chunks. Without the check at the top, the loop would add one empty chunk.
- **A text no longer than `size`** is one chunk. The first chunk already reaches the end, so the loop stops there. Listing the starts up to `length - overlap` looks equivalent, but for `ab` with size 4 and overlap 2 that list is empty, and the chunk is lost.

### Cost

The work is copying letters. The overlap is at most half of `size`, so no letter is in more than two chunks. That makes at most `2n` letters copied for a text of `n`: O(n) time. The chunks we return hold those same letters, so the space is O(n).
