## Cut the front off

Splitting at every delimiter is easy. The care goes into what must not come out: an empty token. Delimiters can stand side by side, or at either end of the text, with nothing between them.

Start with the most direct plan. Find the first delimiter. What is before it is a piece: keep it, unless it is empty. Then copy everything after the delimiter into a new string, `rest`, and do the same again. If no delimiter is left, all of `rest` is the last token.

The picture below runs this on the fourth example. Watch the grid: each row shows the characters one cut copied.

<figure data-figure="cut-front"></figure>

The tokens are right. But the grid shows 15 characters copied for a text of only 8. The last character was copied four times, and nothing about it had changed.

For a text of `n` characters, that can be O(n²) copying. A text of 100,000 delimiters needs 100,000 cuts, and they copy about 5 billion characters. Some languages can share part of a string without copying it, but we shouldn't count on that.

## Scan and cut

The front doesn't have to be thrown away. We only need to remember where it ended, and one position in the text can do that. Call it `i`.

At each step, look at the character at `i`:

- **It is a delimiter.** No token starts here, so move `i` one to the right.
- **It isn't.** A token starts here. Send a second position, `j`, to the right until it meets a delimiter or the end of the text. The token is everything from `i` up to, but not including, `j`. Then move `i` to `j`.

The picture below runs this on the same text. Watch the two delimiters side by side, at 3 and 4. Then watch the last token, which has no delimiter after it.

<figure data-figure="scan"></figure>

This is close to how `strtok` itself works. It remembers a position between calls, and each call returns the next token from there.

### Why it is correct

A token starts only at a character that isn't a delimiter. So it always holds at least that character, and it can't be empty. No rule for empty pieces is needed.

`j` stops at the first delimiter, so a token never contains one, and it is never cut short. And `i` passes a character only when it is a delimiter or already in a token. So nothing is lost.

### Two slips

Many programs store a token when they meet the delimiter after it. On `hello` with the delimiter `,` there is no such delimiter, and that code returns nothing. Here the end of the text stops `j` too, so the last token is kept like any other.

The other slip is to split at the whole string `,;`. In `a,b;c` those two never stand side by side, so nothing is cut. Each delimiter counts on its own.

### Cost

`i` and `j` only move right. Each character is checked at most twice: once by `j`, and once by `i`. One check compares it with up to `d` delimiters, so the time is O(n × d). Here `d` is at most 100. Putting the delimiters in a hash set first makes a check take constant time on average, and the total is then O(n + d).

The tokens hold at most `n` characters together, so the output takes O(n) space. Beyond that, we store two positions.
