## Add spaces until each row fits

The letters of a row are easy to write. The hard part is how many spaces go on each side, because every row needs a different number.

We can avoid working it out. Write the letters of every row first. Then take one row and add a space to both ends. Keep going until the row is `2 * n - 1` characters wide.

The picture below does this for `n = 4`. Count how many rounds each row takes.

<figure data-figure="widen"></figure>

**Why it is correct.** Both ends get a space in the same round, so the letters stay in the middle. A row of `i` letters has `i - 1` spaces between them, which makes `2 * i - 1` characters. That is always odd, and so is the full width. Adding two at a time therefore lands exactly on it.

**Cost.** A string is copied in full each time a space is added this way. There are `n` rows, up to `n - 1` rounds for each, and up to `2 * n - 1` characters to copy in a round. That is O(n^3) time. The rows we return hold O(n^2) characters, so that is the space. With `n` at most 26 it still runs fast, but most of the copying is wasted.

## Build each row, then pad it

Look at the rounds in the first picture. Row 1 took three, row 2 took two, row 3 took one, and row 4 took none. The number of rounds is the number of rows below.

**The insight.** Each row down gains a letter and the space before it. That is two more characters, so each side loses one space. The bottom row has no spaces at its sides. So row `i`, which has `n - i` rows below it, needs `n - i` spaces on each side.

Now a row can be written in one go: the spaces, the letters, the same spaces again. Nothing is measured and nothing is added twice. The picture below does it for `n = 4`. Watch the orange spaces on each side and the sum that checks the width.

<figure data-figure="rows-below"></figure>

**Why it is correct.** The two sides add `2 * (n - i)` characters to the `2 * i - 1` in the middle. The `i` cancels out, and every row is `2 * n - 1` wide. The loop runs from 1 up to `n`, so each row is made once and in order.

**The trap: counting letters instead of characters.** Three letters take five characters, because two spaces stand between them. The picture below runs code that takes only the three letters away from the full width, then halves what is left.

<figure data-figure="counts-letters"></figure>

Rows 1 and 2 come out right, so `example-1` passes. Row 3 is the first to go wrong. The test `rows-5` catches it there.

**The other trap: forgetting the right side.** On a screen, a row with no spaces on the right looks the same. But the strings differ, and `example-1` fails on its first row.

**Cost.** Each character is written a fixed number of times. There are `n` rows of `2 * n - 1` characters, so the time is O(n^2). The rows we return take O(n^2) space. For `n = 26` they hold 26 × 51 = 1,326 characters. The answer itself is that long, so no method can do better than O(n^2).
