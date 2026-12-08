## Type every word

Type the words one at a time. Keep a pointer to the next word, and a count of the room left on the current line. A word goes on the line if it fits with its separating space (no space before the first word of a line). When it doesn't fit, start a new line. Each time the last word of the sentence is placed, one more copy is finished. Stop after `rows` lines.

This is correct. But a screen of 20,000 columns can hold thousands of short words on one line, and 20,000 lines can each repeat that. That is O(rows * cols) time in the worst case, which is far too much work on the largest screens. O(1) space.

## Jump line by line

A line depends only on the word it starts with. There are at most 100 possible starting words, so work out each one once.

For each starting word, type one line and record two things: the word the next line starts with, and how many copies finish on this line. Then walk the rows: start at word 0, add that word's finished count, and jump to its next starting word. Each row is one lookup.

On the first example, `sentence = ["a", "bb", "ccc"]` with `cols = 6`:

| Line starts with | Words on the line | Next line starts with | Copies finished |
|---|---|---|---|
| `a` (index 0) | `a bb` | `ccc` (index 2) | 0 |
| `ccc` (index 2) | `ccc a` | `bb` (index 1) | 1 |
| `bb` (index 1) | `bb ccc` | `a` (index 0) | 1 |

Walk three rows from `a`: row 1 adds 0 and moves to `ccc`, row 2 adds 1 and moves to `bb`, row 3 adds 1. The total is 2.

Building the table costs O(n * cols), at most 100 starts and one line each. Walking the rows costs O(rows). That is O(n * cols + rows) time and O(n) space.
