## Take the palindrome that ends first

Choosing one piece can block others. So the count depends on which piece we choose first.

A long palindrome looks like a good start, but it uses up letters. The picture below shows `aabaa` with `k = 2`, first with the longest piece, then with the piece that ends first.

<figure data-figure="long-or-short"></figure>

The piece that ends first leaves the most string free for the rest. So that is the one to take, again and again.

To do that, we need two things. We must know which pieces are palindromes, and we must meet them in order of where they end.

### Which pieces are palindromes?

A string of 2,000 letters has about 2 million pieces. Reading each one letter by letter means reading over a billion letters.

A longer piece can reuse the work done for a shorter one. It is a palindrome when both of these hold:

- its first and last letters are equal;
- the piece just inside them is a palindrome, or there is nothing inside.

So we keep a table, `pal`. The cell `pal[a][b]` says whether the piece from place `a` to place `b` is a palindrome. The inside is `pal[a + 1][b - 1]`, one row down and one column left. That is why we fill the rows from the bottom up.

The picture below fills the table for `aabaa`. Each step compares two letters and looks up at most one cell.

<figure data-figure="fill"></figure>

### Which ones do we take?

Now read the table one column at a time, from left to right. A column holds every piece that ends at one place, so the pieces come in order of where they end.

We keep `last`, the place where the last taken piece ended. In the column for `end`, a piece is worth taking only if:

- it starts at `last + 1` or later, so it shares no letter with a taken piece;
- it starts at `end - k + 1` or earlier, so it has `k` letters or more.

If such a palindrome exists, take it, add one to the count and move `last` to `end`. The picture below shows this on the filled table.

<figure data-figure="scan"></figure>

Taking `aa` at the front crosses out every later piece that shares a letter with it. The loop never looks at those cells.

### Why this gives the most

Take any best choice of pieces and look at the one that ends first. Our first piece ends at the same place or earlier. So we can swap the two, as the picture below does on the second example.

<figure data-figure="swap"></figure>

Nothing new overlaps, because ours ends no later, and the count is the same.

So some best choice starts with our piece. The same argument then holds for the string after it, and so on to the end. Picking by where things end is called interval scheduling, a greedy method.

It doesn't matter which piece we take when several end at the same place. The string left after them is the same.

### Cost

The table has `n × n` cells, and each takes constant work. The second part looks at each cell at most once. That is O(n²) time and O(n²) space, about 4 million cells for 2,000 letters.
