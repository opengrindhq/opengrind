## Fetch each line from the top

We are asked to delete a line, but a string has no lines. It is one long run of characters, and nothing in it says where line 2 begins.

We can work that out by counting. Line 0 begins at the top. Line 1 begins just past the first newline, and line 2 just past the second. So to fetch any line, start at the top, pass that many newlines, and read up to the next one.

Do this for every line except the deleted one, then put a newline between each line and the next.

The picture below runs this on the last example. Watch the orange in each row: those characters are only walked past.

<figure data-figure="from-the-top"></figure>

The answer is right, but each fetch forgets what the last one learned. It goes back to the top and passes the same characters again.

With `n` characters and `m` lines, each of the `m` fetches may walk over nearly the whole text. That is O(n × m) time. A file of 100,000 lines means about 5 billion newlines to pass. The lines kept take O(n) space.

## Split, delete and join

One walk from the top passes every newline. So that single walk can find every line, if we write each one down as we reach it.

Cutting the text at its newlines like this is called splitting. It gives a list, and a list has what the string lacked: numbered places. Line `index` is the item at `index`. Keep every item but that one, then join the lines that are left.

The picture below runs this on the same example. Watch the newlines. They are gone from the list, and the join puts new ones between the lines.

<figure data-figure="cut-and-join"></figure>

### Why the newlines come out right

A newline sits between two lines, so a text always has one newline fewer than it has lines. The split uses each newline as a cut, and the join puts one in each gap between the lines that stay.

That is why no line needs special care. Delete the first line, the last or the only one, and the join still fills exactly the gaps that remain.

### The trap: a newline at the end

The line after a final newline is empty, but it counts. Some ways of splitting leave it out. Python's `splitlines` does, and so does Java's `split` unless its limit is `-1`.

The picture below makes that mistake on the same text.

<figure data-figure="lost-last-line"></figure>

On the test `trailing-newline` it is worse. The text is `a\nb\n` and the line to delete is line 2, the empty one. The list from `splitlines` has no item 2, so Python raises an error.

### Cost

The split reads each character once. Leaving one line out takes one look at each of the `m` lines. The join writes each remaining character once. That is O(n) time, since a text has at most one more line than it has characters.

The list and the new text hold about as many characters as the file, so the space is O(n).
