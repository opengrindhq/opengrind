## Cursor and next delimiter

Splitting a text at a character sounds simple. The hard part is the last piece, because no delimiter comes after it to say that it is there.

The simplest way is to split the whole text first. The constructor builds a list of all the pieces, and `next` reads along the list. That is correct, and takes O(n) time for a text of `n` characters. But it cuts and stores every piece before anyone asks for one. A caller who wants only the first piece of a long text pays for them all.

The next piece starts right after the delimiter that ended the piece before it. So one position is enough to find it. Call it `pos`, our cursor in the text.

Each call of `next` searches for the first delimiter from `pos` on. What lies before that delimiter is the piece. Then `pos` moves to the position just past the delimiter. If no delimiter is left, the rest of the text is the last piece.

The picture below runs this on the fourth example, `ab,,c,`. Watch the second call of `next`, which starts right on a delimiter. Then watch `pos` leave the text while one piece is still to come.

<figure data-figure="walk"></figure>

### Why has_next needs a flag

Every delimiter has a piece after it, even when the text ends there. So a text with three delimiters always has four pieces. After the last delimiter, `pos` is already past the end, but the fourth piece hasn't been returned.

So `pos` alone can't say whether a piece is left. We keep a flag, `finished`. It turns true in one place only: when `next` finds no delimiter and returns the last piece. `has_next` returns true until then.

The picture below shows what happens without the flag. This version says a piece is left only while `pos` is inside the text. The text is two commas, so it has three empty pieces.

<figure data-figure="still-inside-trap"></figure>

The same mistake breaks empty text. It has one piece, the empty string, but `pos` starts at 0 and there is no character there.

### Why it is correct

Before each call of `next`, `pos` is where the next piece starts. That holds at 0 for the first piece, and stepping past a delimiter keeps it true. The search stops at the first delimiter, so a piece never contains one. No delimiter is passed over, so no piece is lost, empty or not.

### Cost

Each search starts where the last one stopped, so every character is searched once. Copying a piece out takes time equal to its length. Together, all the calls take O(n) time. A single call can still be slow if its piece is long.

Beyond the text, we store a position and a flag, so the extra space is O(1). The pieces themselves belong to the caller.

A tempting shortcut is to cut the front off the text after each piece and search from 0 again. The answers are the same. But every cut copies the rest of the text, which is O(n²) work when the pieces are short.
