## Fill the line, then start the next

Keep the width of the line being written, starting at 0 on an open first line. For each letter, look up its width. If adding it keeps the line at or under 100 pixels, add it. If not, the letter starts a new line: count one more line, and the line's width becomes this letter's width.

Letters are never split, so this one left-to-right pass gives the lines in order. At the end, the count of lines is the answer, and the current width is the width of the last line.

Each letter is looked at once, so the time is O(n), where n is the length of the string, and the extra space is O(1).

Adding up all the widths and dividing by 100 is wrong. It ignores where the breaks fall, and a letter can't be split to fill a gap.

## Walk through an example

Take `widths` where every letter is 7 pixels, and `s = "quickbrownfoxjumps"`.

| Letters on the line | Line width | Next letter | Width if added | Action |
|---|---|---|---|---|
| q to j (14 letters) | 98 | u | 105 | start line 2 |
| u (line 2) | 7 | m | 14 | add |
| u, m, p, s | 28 | none | | done |

The answer is `[2, 28]`. The first line holds fourteen letters, and the second holds the last four.
