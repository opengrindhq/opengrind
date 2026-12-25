## Compare every substring

A repeated piece can start anywhere and have any length, and its two copies may overlap.

The plain way is to try every piece. Go through the lengths from longest to shortest. For each length, cut a piece at every start and put it in a set. If a piece is already in the set, it appears twice. Longer lengths were tried first, so its length is the answer.

The picture below runs this on `baaab`. Watch the last step, where `aa` turns up a second time.

<figure data-figure="every-piece"></figure>

Overlapping copies need no special care. They start at different positions, so both get cut.

A string of `n` letters has about `n²` / 2 pieces, and each can be `n` letters long. The time is O(n³). The set holds up to `n` pieces of one length, so the space is O(n²). With 2,000 letters and no long repeat, this cuts about 1.3 billion letters in all.

## Table of start pairs

Two copies of a piece are two starts whose letters match for a while. So take two starts, `i` and a later `j`, and ask how many letters match from there.

Counting letter by letter would repeat work. After the first letter, the rest of the count is the count for starts `i + 1` and `j + 1`. So there are two cases:

- If the letters at `i` and `j` are the same, the count is one more than the count one letter later.
- If they differ, nothing matches from this pair. The count is 0.

Keep the counts in a table, with a row for `i` and a column for `j`. One letter later in both is one row down and one column right. So fill the rows from the bottom up, and that cell is always ready. An extra column of 0 stands for "past the end".

The picture below fills the table for `baaab`. At each match, watch the blue cell: its count is reused, not counted again. Then watch the top row, where `b` meets `a`: the count is 0, even with a match of 2 right after it.

<figure data-figure="pair-cells"></figure>

The answer is the largest cell in the table, wherever it is. Filling a table from smaller answers like this is called dynamic programming.

### Why nothing is missed

Two copies of a piece start at some pair `i` and `j`, and every pair has a cell. The cell counts every letter that matches from there, so it is at least as long as the piece. And a count of 3 is itself a piece of 3 letters that appears twice. So the largest cell is exactly the answer.

### The traps

Don't cap a count so that the copies stay apart. On `aaaa` that gives 2, but `aaa` appears at starts 0 and 1, so the answer is 3.

A mismatch must give 0. If the cell keeps the later count instead, matches on both sides of a gap get joined. On `mississippi` that finds 5, but the answer is 4, for `issi`.

### Keep only two rows

A cell reads one cell, in the row below. So two rows are enough: `next_row`, already finished, and `cur`, the one being filled. The largest count goes in `best`, because its row may be thrown away.

The picture below fills the same table a whole row at a time.

<figure data-figure="two-rows"></figure>

### The cost

There are about `n²` / 2 pairs, and each takes constant work, so the time is O(n²). Two rows of `n + 1` numbers make the space O(n).
