## Build each row from its number

The pattern is easy to see. The slips come later, at row 10, where the number no longer fits in one character.

**The plain way.** Use two loops. The outer loop picks a row number `i`. The inner loop starts with an empty row and adds the text of `i` to it, one copy at a time. For `n = 3` that is 1 + 2 + 3 = 6 copies.

Is there a faster way? No. The answer is made of those copies, and each one has to be written. So here the plain way is also the best one. What is left is to get each row exactly right.

**The insight.** The row number is used twice. It is the text to write, and it is the number of copies. So a row can be made from `i` alone, without looking at the row above it.

The picture below makes the rows for `n = 3`. Watch the table at the top, then the row growing under it.

<figure data-figure="copy-by-copy"></figure>

Some languages can write the inner loop in one short line, such as `str(i) * i` in Python. That saves code, not work: every copy is still written.

**Copies are not characters.** Up to row 9, the text is one character, so row `i` is also `i` characters long. That stops at row 10. The picture below makes ten rows, with one copy in each cell. Watch the last step.

<figure data-figure="ten-rows"></figure>

A loop that stops when the row is `i` characters long passes up to `n = 9`. The test `ten-rows` catches it, because row 10 comes out half as long as it should.

**Why it is correct.** The outer loop visits every row number from 1 to `n` once, so no row is missing and none is made twice. The inner loop runs `i` times, so row `i` gets exactly `i` copies. Each new row goes to the end of the list, so the rows stay in order. For `n = 0` the outer loop never runs, and the list stays empty.

Starting at 0 adds an empty row at the top. Stopping at `n - 1` drops the last row. The test `one-row` catches both.

**The trap: one character per number.** A digit can be found by counting on from the character `0`. That looks neat, and it works for the first nine rows. The picture below runs it on the test `ten-rows`.

<figure data-figure="out-of-digits"></figure>

Turning the number into text has no such limit. The text grows when the number does.

**Cost.** Row `i` has `i` copies, so all the rows together hold 1 + 2 + … + `n` copies. That is `n * (n + 1) / 2`, which grows like `n * n`. A copy is at most two characters here, because `n` is at most 50. So the time is O(n^2). The list we return holds all those copies, so the space is O(n^2) too. For `n = 50` it is 1,275 copies, or 2,505 characters.
