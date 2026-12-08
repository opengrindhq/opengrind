## Fill each line, then spread the spare spaces

Build the lines one at a time. Start a line with the next unplaced word, and keep adding words while the line still fits with one space between each pair. That is the greedy choice: each line takes as many words as it can hold.

Once a line's words are chosen, the spare spaces are `max_width` minus the total length of those words. A line with `g` gaps, one fewer than its word count, gives each gap the quotient of the spare spaces divided by `g`. The remainder goes one each to the left gaps, until none are left.

Two lines are special. A line with a single word has no gaps, so the word goes at the left and the rest is padding on the right. The last line of text is left-justified the same way, with single spaces between its words.

Walk through `["Pack", "my", "box", "with", "five", "dozen", "jugs"]` at width 12:

- Line 1: `Pack`, `my` and `box` fit, since 4 + 1 + 2 + 1 + 3 = 11. Adding `with` would need 16, so the line stops. The spare spaces are 12 − 9 = 3 over 2 gaps. Each gap gets 1, and the extra one goes to the left gap. The line is `Pack  my box`.
- Line 2: `with` and `five` fit in 9. Adding `dozen` would need 15. The spare is 12 − 8 = 4 over 1 gap, so the line is `with    five`.
- Line 3: `dozen jugs` is the last line, so it is left-justified and padded: `dozen jugs  `.

Each word is read once while packing, and each output line is built once. The time is O(total characters), and the space is the output itself.
