## Compare at every start

Try each start position in the text. At each one, compare the pattern letter by letter until a letter differs or the whole pattern has matched. Count the starts where the whole pattern matched. This is correct, because every possible start is checked on its own, so overlapping matches are counted too.

The cost is in the repeated letters. A text of one repeated letter, with a pattern of the same letter, makes each window walk the whole pattern. Time is `O(n*m)` in the worst case, where `n` is the text length and `m` is the pattern length. Space is `O(1)`.

## Z-function on pattern plus text

Join the pattern, a separator that is not a letter, and the text into one string. For each position of that string, measure how many letters from that position match the start of the string. Reuse earlier measurements: a match that covers a later position already tells you what its letters are, so no letter is compared twice. The separator stops any match from running past the pattern into the text.

At the end, count the positions in the text part whose match reaches the pattern length. Time is `O(n + m)` and space is `O(n + m)` for the joined string and the stored lengths.

On example 1, text `cacaca` and pattern `ca`, the joined string is `ca#cacaca`. The text starts after the pattern and separator, at joined index 3:

| Joined index | Text start | Letter | Match length | Full match? |
|---|---|---|---|---|
| 3 | 0 | c | 2 | yes |
| 4 | 1 | a | 0 | no |
| 5 | 2 | c | 2 | yes |
| 6 | 3 | a | 0 | no |
| 7 | 4 | c | 2 | yes |
| 8 | 5 | a | 0 | no |

At joined index 3 the match is 2 letters long: `ca` matches, then the separator stops it. Three positions reach length 2, so the output is 3.
