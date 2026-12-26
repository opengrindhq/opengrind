## Split every line

The question is not hard to code. What goes wrong is the counting: does an empty line count, and does the last line need a newline after it?

The plain way is to split the whole text at each newline. The pieces are the lines in order, and empty lines keep their place. Step through the picture to see which piece to return.

<figure data-figure="pieces"></figure>

If the list has fewer than ten pieces, the file is too short, so return the empty string.

### Why it is correct

Every newline ends exactly one line, so each line of the file becomes one piece. There is one exception. A newline at the very end leaves an extra empty piece, as in `nine-lines-final-newline`. That piece can have index 9 only when the file has nine lines. Then the code returns the empty string, which is the right answer.

### Cost

The split reads the whole text and copies every line. With `n` characters, that is `O(n)` time and `O(n)` space. A file of 200,000 lines makes a list of 200,000 pieces, and we return one.

## Stop at the tenth line

Nothing after the tenth line can change the answer. So find where that line begins and ends, and copy only that.

A line begins just past the newline that ended the line before it. So one search for a newline passes one line. The picture shows these searches on a text of three lines, which is too short.

<figure data-figure="short-text"></figure>

Now the first example. Watch the last two rows: the code returns before it reads them.

<figure data-figure="log"></figure>

### Why it is correct

Each search begins just past the last newline, so it finds the very next one and never skips a line. An empty line is passed too: its newline is the first character the search looks at. After nine newlines, `start` is where the tenth line begins.

That line ends at the next newline. If there is none, it runs to the end of the text.

### Cost

The code stops at the end of the tenth line. When that is also the end of the file, it has read everything, so the worst case is still `O(n)` time. On a long file with short lines, it reads very little. The only copy is the line returned, so the space is `O(L)`, where `L` is the length of that line.

## Where the counting goes wrong

**Asking for ten newlines.** The last line does not have to end in a newline. The test `ten-lines-no-final-newline` catches this one.

<figure data-figure="no-final-newline"></figure>

**Dropping empty lines.** An empty line is still a line. The test `blank-lines-before-tenth` catches this one.

<figure data-figure="dropped-lines"></figure>

**Splitting at other characters.** Python's `splitlines` also ends a line at a carriage return, `\r`. Here only `\n` does. In `carriage-returns-kept`, the answer is `row 10` with its `\r`, and `splitlines` loses that last character.
