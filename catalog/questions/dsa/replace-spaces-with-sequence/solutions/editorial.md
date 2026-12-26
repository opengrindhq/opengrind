## Replace every space

A space is one character, but `@40` is three. So the new string can be longer than the text, and the new characters need room.

The direct way is to change the text itself. Find a space, put `@40` in its place, and look for the next one. Each change moves every later character two places to the right, or writes the whole string again.

Take a text of 100 spaces, the longest allowed. Writing the string again for each space writes 102 characters, then 104, up to 300. That is 20,100 characters for a new string of 300. With n characters and k spaces, it takes O(n · k) time.

What a character becomes depends only on that character. A space becomes `@40`, and anything else stays the same. So leave the text as it is, read it once, and write one piece of the new string, `out`, for each character. Nothing already written ever has to move.

At 100 characters both ways finish at once. Reading once is still the better choice, because it is simpler and stays fast on a long text.

The picture below runs this on `"  padded  "`, which has two spaces at each end. Watch the lower row: each piece stands straight below the character it came from.

<figure data-figure="one-pass"></figure>

### Why it is correct

Every character is read exactly once, and its piece goes on the end of `out`. So no space is missed, no two spaces are merged, and the order stays the same.

The code never reads `out` again, so an `@40` that was already in the text is safe. The text `"@40 x"` gives `"@40@40x"`: the first `@40` was copied, and the second replaced the space. An empty text gives an empty string.

### Splitting into words

It is tempting to split the text into words and join them with `@40`. That works for `"hello world"`. The picture below runs it on `"  padded  "`. Watch what is left after the split.

<figure data-figure="split-loses-spaces"></figure>

In Python, `split()` with nothing in the brackets drops the spaces at both ends. It also treats two spaces in a row as one gap, so `"a  b"` gives `"a@40b"` and not `"a@40@40b"`.

### With a library call

One call can do all of this, such as `text.replace(" ", "@40")` in Python or Java. In JavaScript, that same call changes only the first space: `"one two three"` becomes `"one@40two three"`. Use `replaceAll` there. An interviewer may still ask for the loop.

### Cost

Each character is read once and gives at most three characters, so the time is O(n). The new string holds n + 2k characters, at most 300 here, so the space is O(n).
