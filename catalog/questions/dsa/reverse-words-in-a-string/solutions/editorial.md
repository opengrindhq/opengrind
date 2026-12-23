## Scan from the end

The words are easy to put in reverse. The spaces are the hard part. There may be extra ones at either end or between two words, and none of them may reach the answer.

The answer starts with the last word of the string. So read the string from its right end. At a space, step past it. At a letter or digit, a word ends there. Keep moving left until a space or the start of the string, and copy that stretch as one word. The scan finds the last word first, so the list fills in the right order.

The picture below runs this on `" I  do so "`. Watch the list. It grows only at a word, and the crossed-out spaces never reach it.

<figure data-figure="scan"></figure>

At the end, join the words with one space between neighbours. The answer is `"so do I"`.

### Why it is correct

Every character is either skipped as a space or copied as part of one word. So no word is lost, and no extra space gets in. The only spaces in the answer are the ones the join writes.

The first word needs care when no space stands before it. In `"blue sky"`, the scan of `blue` must go all the way to position 0. A loop that stops at position 1 returns `"sky lue"`.

### Cost

The scan only moves left, so it looks at each character at most twice. That is O(n) time. The list holds a copy of every word, so the space is O(n).

## Split and join

Most languages can cut a string into words for us. Then the work is three small steps: cut, reverse the list, join. The danger is in the cut.

The first idea is to cut at every single space. The picture below shows what that does to the same string, and then a better cut. Count the pieces each one leaves.

<figure data-figure="cuts"></figure>

An extra space leaves an empty piece. The join can't tell an empty piece from a word, so it puts a space beside it. On `"x  y"` this returns two spaces between `y` and `x`, where one is wanted.

So cut at runs of spaces, where a run is one or more spaces in a row. Each run is one gap, so no empty piece is left in the middle. A run at either end can still leave one, so drop those too. Now the pieces are the words and nothing else.

The languages do this in different ways:

- **Python:** `split()` with no argument cuts at runs and drops the ends. `split(" ")` cuts at every single space.
- **Java:** split on `\s+`, which means one or more spaces. Trim the ends first, or a space at the start leaves an empty first piece.
- **JavaScript:** split on one space, then filter out the empty pieces.
- **C++:** reading words from a string stream skips any run of spaces.

### Why it is correct

The cut keeps every word whole and in order, so reversing the list gives the order we want. The join writes one space between two words and nothing at the ends.

### Cost

The cut, the reversal and the join each pass over the text once, so the time is O(n). The words and the joined string take O(n) space. This costs the same as the scan from the end, with less code to get wrong.
