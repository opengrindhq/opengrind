## Try every pair of cuts

Two cuts make three pieces, and all three must be palindromes: they must read the same both ways. One good piece proves nothing about the other two, so we can't settle a cut by looking at one end.

The plain way tries every pair of cuts. A pair of cuts is the same thing as a middle piece. What stands before it is the first piece, and what stands after it is the last piece. So a grid with a cell for every middle piece holds every way to cut.

The picture below runs this on `aabcbb`. Watch the first piece: `a` is read again at every step of its row, and so is `aa`.

<figure data-figure="every-cut"></figure>

It is correct, because no cut is skipped. But n letters give about n²/2 pairs of cuts, and reading the pieces of one can take n steps. That is O(n³) time. A string of 2,000 letters has about 2 million pairs, which is too slow. In Python the copied pieces take O(n) space.

## Expand from the centers

The reading is the waste, so look at what each piece can be. A first piece always starts at the front, so its end alone names it. There are only n of them. A last piece always ends at the back, so there are only n of those too. Check each one once, and keep the answers in two rows.

<figure data-figure="outer-pieces"></figure>

Only the middle piece can start and end anywhere. But a palindrome is built from its center out. Add one letter on each side, and it stays a palindrome exactly when the two letters match. So grow each middle piece from its center, one pair at a time. One comparison settles each new size.

At every size, look up the two sides. The first piece must end just before the middle, and the last piece must start just after it. If both answers are true, we have a cut.

When a pair differs, that center is finished. Every wider piece round it holds the same pair. The center can be a letter, for odd lengths, or the gap between two letters, for even ones.

The picture below runs it. Watch the last step. The letter `c` alone fails, but one pair out, `bcb` has `aa` before it and `b` after it.

<figure data-figure="grow-middle"></figure>

### Why no cut is missed

Take any cut that works. Its middle piece is a palindrome, so it has one center, and growing from that center reaches it. Its two sides are palindromes, so both rows say true. And we return true only when all three pieces have been checked.

### The traps

Taking the shortest first piece and never going back fails on `aaba`. It takes `a`, and `aba` can't be cut into two palindromes. But `aa`, `b`, `a` works.

Growing only from letters misses every middle of even length. On `aabbaa` it returns false, but `aa`, `bb`, `aa` works.

Looking up the sides only when the growing stops is wrong too. On `aaa` the widest middle takes the whole string. The cut that works has the single letter in the center.

### The cost

Filling the two rows reads at most n letters for each of n places: O(n²). There are 2n centers, and each grows at most n/2 times, with one comparison and two lookups each time. So the total is O(n²) time. The two rows take O(n) space.
