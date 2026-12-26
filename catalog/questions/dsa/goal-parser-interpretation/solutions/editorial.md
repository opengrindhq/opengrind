## Scan the pieces from the left

Decoding one piece is easy. The hard part is knowing where each piece ends, because the three kinds have different lengths: 1, 2 and 4 characters.

A fixed step can't work. Suppose we moved two characters for every bracket. On `(al)` we would stop at the `l`, in the middle of the piece.

So how much of a piece must we read before we know which one it is? The picture below lines the three up. Step through it.

<figure data-figure="tell-apart"></figure>

A `G` is settled by its first character. An opening bracket needs one more: `)` means the empty pair, and `a` means the al piece. Two characters are always enough.

Once we know the piece, we know its length. Add the length to the start, and we have the start of the next piece. We also know one start for certain: position 0. So one walk from the left finds every piece.

The picture below walks the first example, `G(al)()G`. Watch the two bracket pieces. They start the same way, and the orange character decides both the letters and the size of the jump.

<figure data-figure="walk"></figure>

In code, `i` is the start of the current piece. Each pass of the loop checks `command[i]`, and `command[i + 1]` if that was a bracket. It adds the letters to `out` and moves `i` by 1, 2 or 4.

### Why it is right

The first piece starts at position 0. After that, each start comes from the exact length of the piece before it. So `i` always stands on the first character of a piece, never inside one. Every piece is decoded once, in order.

Reading `command[i + 1]` is safe too. It happens only after an opening bracket, and a bracket is never the last character of a command.

### Two near misses

**Removing the brackets** looks like it works, since `(al)` does become `al`. But an empty pair then becomes nothing at all. On `G()G` it returns `GG`, and the answer is `GoG`.

**Decoding only the empty pairs** leaves the brackets of the al piece in the result. On `(al)G()` it returns `(al)Go`, and the answer is `alGo`.

### Two replace calls

Most languages can also do this with their own text tools: replace every `()` with `o`, then every `(al)` with `al`. That is correct. An empty pair and an al piece never share a character, and neither replacement creates a new piece of the other kind. The order of the two calls doesn't matter.

It is a fine answer for this question. The walk is still worth knowing, because it keeps working when a piece needs more than a fixed swap.

### Cost

Each pass reads at most two characters and moves forward by at least one. So a command of `n` characters takes at most `n` passes, which is O(n) time. The result holds at most `n` letters, so the space is O(n).

Cutting a string into pieces like this is called tokenizing, the first step of most parsers.
