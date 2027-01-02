## Write the names, then slip the books in

Two counts run through the answer. The authors are numbered from start to end, but the letters start again inside each author. Mixing the two is the easy mistake.

One way to keep them apart is to do them one at a time. First write every author's numbered line. Then go through the authors again and insert each book below its author.

The picture below runs this on the third example. Watch the orange lines: they were already written, and a new book pushed them down.

<figure data-figure="slip-in"></figure>

The result is right, but we move lines we had already placed. A list keeps its items side by side, so inserting in the middle shifts everything after it.

With `a` authors and `b` books in all, one book can push down almost `a` lines. That is O(a × b) time on top of writing the lines. With 1,000 authors and 26 books each, it adds up to about 13 million moves. The lines themselves are the only space used, so the space is the total length of the output.

## Write each line in its final order

The moves happen because we write the lines out of order. But the input is already in the right order: a name, that author's books, then the next name. So if we read it row by row, every line can go straight to the end.

That leaves the letter. A book's letter depends only on how many books come before it in its own row. No books before it means A, one means B, two means C.

So use two loops. The outer one counts the authors from 1. The inner one goes through one author's books and counts `position` from 0. Each new row starts a new inner loop, so `position` goes back to 0 without any extra code.

The picture below runs this on the same example. Watch the arrow under the letters: it returns to A at the first book of each author. Eli has no books, so the inner loop does nothing there.

<figure data-figure="in-order"></figure>

To turn `position` into a letter, step that far along from A. Letters have character codes in a row, so the code for A plus `position` is the code for the letter we want. An author has at most 26 books, so we never step past Z.

### Why it's correct

Each name and each book is read once and written once, in the order the answer asks for. The number counts only authors, because only the outer loop changes it. The letter counts only books in the current row, because `position` belongs to the inner loop.

The mistake to avoid is a letter counter that lives outside the outer loop. The picture below runs that version on two authors with one book each. The second author's book comes out as B.

<figure data-figure="carried-on"></figure>

One test with a single author can't show this. You need an author with a book, then another author with a book.

### Cost

Every string is copied once into its line, and nothing moves afterwards. The time is O(total length of the output). The space is the same, because the lines are the answer we return. No method can do better, since the answer has to be written.
