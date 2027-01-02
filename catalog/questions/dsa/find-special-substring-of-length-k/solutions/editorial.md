## Test every window of length k

Finding `k` equal letters side by side is easy. The hard part is knowing that they are a whole block, and not a piece of a longer one.

The direct way is to test every window, which is a stretch of `k` letters in a row. A window matches when two things hold:

- All its letters are the same.
- The letter just before it and the letter just after it are not that letter too. At an end of the string there is no such letter, which is also fine.

The picture below walks `bbbacc` with `k = 2`, the fourth example. Each row tests the window at one start. Look for the red letter, which is the reason a window fails.

<figure data-figure="every-window"></figure>

The first two windows both hold two `b`s, and both fail because of the third `b`. We read the same block twice to learn one fact: it is too long.

There are up to `n` windows, and each reads `k` letters, so this takes O(n · k) time. It keeps only a few numbers and letters, so it is O(1) space. With 100 letters and `k = 50`, that is 51 windows and 2,550 letter checks. It passes at this size, but most of those reads are repeats.

## Group equal letters into runs

A whole block has no equal letter beside it, because it already holds all of them. So once we know where a block starts and ends, the neighbours need no check. Only its length matters.

We find those edges in one pass. Keep the position of the block's first letter in `start`, and move `i` along the string. While `s[i]` equals `s[start]`, the block goes on. When it differs, the block is over:

- Its length is `i - start`. There is no extra one to add, because `i` is already past the block.
- If the length is exactly `k`, return `true`.
- If not, the next block starts at `i`.

The last block has no different letter after it. So `i` goes one position past the last letter, and the end of the string ends that block too.

The picture below runs this on the same string. Watch for the brace: a block gets its length only at the step that ends it.

<figure data-figure="measure-blocks"></figure>

Such a block is often called a run, and this is a scan over runs.

### Why it is correct

Every letter belongs to exactly one block, and the pass measures the blocks one after another. So no block is missed, and none is cut short. If one has length `k`, we return `true` when it ends. If the pass finishes, no block had that length, and the answer is `false`.

### The traps

It is natural to stop the loop at the last letter. The version below does that, and it loses the block at the end.

<figure data-figure="last-block-lost"></figure>

The other trap is answering too early. Returning `true` as soon as `k` equal letters have been read gives `true` for `aaaa` with `k = 2`. That block is 4 long, so the answer is `false`. Wait until the block ends, then compare.

### Cost

The loop takes at most `n` steps, and each does a fixed amount of work. That is O(n) time, whatever `k` is. We store two positions and a length, so it is O(1) space.
