## Join finished pieces, then write them out

An operator comes before its operands, and an operand can be a long expression of its own. When you read `*` in `*+pq-mn`, you don't know where its left operand ends or where its right one starts.

### Start with the last operator

One operator is always easy: the last one. No operator comes after it, so the next two characters are plain letters. In `*+pq-mn` it is the `-`, and its operands are `m` and `n`.

Join the three into one piece, and treat that piece like a letter. Then look for the last operator again, until one piece is left.

This is correct but slow. Each search starts from the end again and walks past the same pieces. With `n` characters there are about `n / 2` operators, and one search can pass about half the string: O(n²) time.

### Read from the end, once

Everything after the last operator is a finished piece, so we never need to start again. We only need to remember the finished pieces, and which one starts first.

Read the characters once, from right to left:

1. A letter is a finished piece. Put it on top of a pile.
2. An operator takes the top two pieces. The top one is its left operand, and the one under it is its right.
3. The two become one piece, which goes back on top.

A pile where you add and take only at the top is called a stack.

The picture below runs this on the first example. Watch `[-, m, n]`: it waits at the bottom while the `+` takes the two pieces above it.

<figure data-figure="waiting"></figure>

### Write the piece out

The one piece left holds each operator with its left and right operands. To write it out, keep a to-write list and take its top item each time. A letter, an operator sign or a parenthesis is written. An operation is replaced by its five parts: `(`, left operand, operator, right operand, `)`.

The picture below does this for `-a*bc`.

<figure data-figure="write-out"></figure>

Why not join text at each operator? In `+a+b+cd`, the text of `(c+d)` would be copied again by every operator before it. On a long chain that is O(n²) work. Writing at the end writes each character once.

### Why it is correct

From top to bottom, the pieces on the stack always stand in the order they have in the string. An operator's left operand starts right after it, so it is on top. Its right operand starts where the left one ends, so it is directly under it. The pieces below belong to operators further left, and they are not touched.

### Slips

**Changing sides.** The first piece you take is the left operand. The picture below runs the wrong order on `/pq`, the `swap-trap` test.

<figure data-figure="swapped"></figure>

**Parentheses.** Every operation gets a pair, the outermost one too. A lone letter gets none, so `x` stays `x`.

**Deep recursion.** On a long chain, a recursive function that writes the piece out goes about 50,000 calls deep. Many languages stop far sooner by default; Python stops near 1,000. The to-write list has no such limit.

### Cost

Each character adds one piece, and each piece is taken at most once. Each symbol of the answer is written once, and the answer is less than twice as long as the input. So this is O(n) time. The pieces hold every character, so it takes O(n) space.
