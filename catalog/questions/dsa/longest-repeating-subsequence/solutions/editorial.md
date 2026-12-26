## Try every pair of choices

Two copies of one string are hidden in the text, and either copy may skip letters. We don't know which letters to skip.

The plain way is to try everything. Give each copy its own place in the text, `i` for the first copy and `j` for the second. From there, one of three things happens:

- The first copy skips its letter.
- The second copy skips its letter.
- Both use their letter as the next one of the string. This needs the same letter at two different indexes.

Keep the longest result. The picture below runs this on `AA`. Watch the orange letters: when both copies are at one index, there is no "both" line.

<figure data-figure="every-choice"></figure>

It is correct, because every way to read two copies is one path down the tree. But the same pair of places comes back again and again, and is worked out from scratch each time. Each extra letter multiplies the calls by up to about six, so the time is O(6^n). At 100 letters it never finishes. The calls waiting at any moment take O(n) space.

## Table over pairs of prefixes

There are only `n` × `n` pairs of places, so work each one out once and write it down.

A prefix is a beginning of the text. Let `best[i][j]` be the answer when the first copy may use only the first `i` letters, and the second only the first `j`. A copy with no letters spells nothing, so row 0 and column 0 are 0.

For any other cell, look at the last letter of each prefix:

- **The same letter at two indexes.** Both copies can end with it. The cell is the one up and to the left, plus one.
- **Anything else.** The two last letters can't be used together, so one copy drops its own. The cell is the larger of the cell above and the cell to the left.

"Anything else" includes the diagonal, where both prefixes end at one index. The letters are equal there, but they are one letter of the text. The picture below fills the table for `ABAB`. Watch the diagonal turn orange: no cell on it ever adds one.

<figure data-figure="table"></figure>

The last cell lets both copies read the whole text, so it is the answer. Here it is 2: `AB` from indexes 0 and 1, and `AB` again from indexes 2 and 3.

This is the longest common subsequence of the text with itself, with one rule added: a letter never matches itself.

### Why each cell is right

Say the last letters are the same, at two indexes. Take any best pair of copies for this cell. If it uses neither last letter, add them both and get a longer string. If it uses one or both, swap its last pair for this one. The string is no shorter either way, so using the pair never loses.

In every other case the two last letters can't be the string's last pair. So at least one copy doesn't use its own, and dropping it costs nothing. The two neighbours cover both choices.

### The traps

Without the index check, every letter matches itself. `AA` then gives 2, the whole text, but the answer is 1.

Banning an index from the second copy once the first has used it is too strict. `AAAA` then gives 2, but the answer is 3: one copy reads indexes 0, 1, 2 and the other 1, 2, 3.

Counting spare letters ignores order. `ABCCBA` has three spare letters, but only one letter can be read twice in order.

### The cost

There are `n` × `n` cells and each reads three finished ones, so the time is O(n²). At 100 letters that is 10,000 cells. The table takes O(n²) space. Each row reads only the row above it, so two rows would be enough for the length alone.
