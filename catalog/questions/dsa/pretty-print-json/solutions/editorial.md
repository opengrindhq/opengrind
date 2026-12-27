## Track depth and the pending piece

Splitting the text is easy. The hard part is that a character doesn't tell you two things about its line: how far to indent it, and whether it is finished.

**How far to indent.** A line sits inside every brace and bracket that is still open. So its indent is that count, times four spaces. We could find the count by rereading the text from the start for every line. With up to 2,000 lines over 2,000 characters, that repeats the same counting again and again.

But the count changes by at most one at each character. An opening brace or bracket adds one, a closing one takes one away, and nothing else touches it. So we carry one number along, called `depth`.

**Whether the line is finished.** Take a plain character such as `a`. More text may follow it, so we can't print it yet. It waits in a short string called `pending`. An opening bracket or a comma joins what waits and ends the line, so we print it there and then.

A closing bracket is different. It ends the line before it, and starts one of its own. That new line isn't finished either, because a comma may follow. So the closing bracket waits in `pending` too.

The picture below runs this on the fourth example. Watch the two middle rows: the indent for the next line, and the characters waiting. Look closely when `}` is read. The waiting `]` is printed at the old depth, and only then does the depth fall.

<figure data-figure="walk"></figure>

### Why it's correct

`depth` is always the number of brackets open around the next line. A line is printed only when nothing more can join it: at an opening bracket, at a comma, or when a closing bracket has to start a new line. The last closing bracket has nothing after it to end its line, so we print it once the text is over.

When a closing bracket is read, the order matters. What waits is still inside the bracket, so it is printed first, at the deeper level. Then `depth` goes down, and the bracket lines up with the line that opened it. In `{a:1}`, lowering the depth first would print `a:1` with no indent.

If nothing waits, as in `{}`, there is no line to print before the closing bracket. Skip it, or the result gets an empty line.

### Printing a closing bracket too early

It is tempting to print a closing bracket as soon as it is read. After all, its indent is already known. The picture below tries that on `[[],1]`.

<figure data-figure="too-early"></figure>

The indent was right, but the line wasn't finished.

### Cost

Each character is read once. The rest of the work is writing the lines, so the time is O(n + size of the output), and the space is O(size of the output). The spaces can far outweigh the text: 1,000 lists nested inside each other are 2,000 characters, but their lines hold about 4 million.
