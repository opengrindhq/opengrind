## Split the lines, then sort the word lines

There is one approach, and it is the sensible one at these limits. Read the lines once and sort each into one of two lists. A line is a number line when the first word after its identifier starts with a digit. Every other line is a word line.

Sort only the word lines. Compare them by their text first, which is everything after the identifier. If two texts are equal, compare the identifiers. Each comparison reads one line's text, so the sort costs O(n · L log n) time, where n is the number of lines and L is the longest line.

Then join the two lists, word lines first. The number lines were never sorted, so they keep their input order.

Walk through example 1, `logs = ["n2 1 7", "kit cat hat", "b9 red sun", "z1 cat hat", "d5 8 0"]`:

| Line | Kind | Text | Identifier |
|---|---|---|---|
| n2 1 7 | number | 1 7 | n2 |
| kit cat hat | word | cat hat | kit |
| b9 red sun | word | red sun | b9 |
| z1 cat hat | word | cat hat | z1 |
| d5 8 0 | number | 8 0 | d5 |

The word lines sort to kit cat hat, z1 cat hat, b9 red sun. The texts "cat hat" tie, so kit (before z1) comes first. The number lines follow in input order: n2, then d5.

The result is `["kit cat hat", "z1 cat hat", "b9 red sun", "n2 1 7", "d5 8 0"]`.

The limits are small, with at most 100 lines of at most 100 characters, so this is fast. Every line is read a constant number of times, and the sort does the rest.
