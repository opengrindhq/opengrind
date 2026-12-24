## Read four at a time and copy what is needed

`read4` always works in fours, but the file and `n` don't. The last piece of the file may be short, and `buf` may need only part of a piece. So how many characters of each piece do we copy?

One call gives at most four characters, so we call `read4` again and again. Each call writes into the same four slots, called the chunk here. The simplest version copies all four slots every time.

The picture below runs that version on the last example, the file `planet` with `n = 8`. Watch the last two slots of the chunk.

<figure data-figure="copy-all"></figure>

The second call wrote only two slots. The other two still held `a` and `n` from the first call, and they were copied again. Nothing in the chunk shows which slots are new. The number `read4` returns does: it is `count`, and the first `count` slots are the new ones.

So copy only the first `count` slots. The picture below runs this on the same file. The crossed-out slots are old.

<figure data-figure="file-ends"></figure>

The loop stops when a call returns 0. The answer is 6, the number of characters copied, not `n`.

There is a second limit. `buf` has room for `n` characters and no more. So each pass copies the smaller of two numbers: `count`, and `n - total`, the characters still missing (`total` is the number copied so far). The code calls this `take`.

The picture below runs the first example, where the last chunk holds more than `buf` needs.

<figure data-figure="buf-full"></figure>

### Why it is correct

`read4` gives the file's characters in order, and we copy each chunk from its front. Characters stay uncopied only in the last chunk, when `buf` is full. So `buf` always holds the start of the file, with nothing skipped or repeated.

The loop ends for two reasons only. Either `buf` has its `n` characters, or `read4` returned 0 and the file has no more. In both cases `total` is the right answer.

### The traps

- **Stopping at a short answer without copying it.** On `orbit-exact-tail` the file is `orbit` and `n` is 5. The second call returns 1, and that one character is the `t` we still need. The buggy version returns `orbi`.
- **Forgetting the second limit.** On `cut-mid-chunk`, `n` is 9 and the third chunk has four characters. Copying all four runs past the end of `buf`.
- **Never checking for 0.** On `example-2` the file has 2 characters and `n` is 4. A loop that waits for all 4 never ends.

### Cost

Each character is copied into the chunk once, and into `buf` at most once. We call `read4` about once for every four characters, plus at most one call that returns 0. So the time is O(n). The chunk always has four slots, so the extra space is O(1).
