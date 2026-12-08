## Check every piece

Take each start position and extend the piece one entry at a time. Keep the largest value seen so far, and count the piece whenever that value lies between `left` and `right`. Every piece is checked once, so the count is right. But a list of 100,000 entries has about 5 billion pieces, so this is O(n²) time and O(1) space.

## Remember the last blocker and the last in-range entry

Walk left to right and ask, for each position, how many pieces ending there are valid. Two positions decide it:

- The latest entry above `right`. Any piece that reaches back to it has a largest value that is too big, so only starts after it are possible.
- The latest entry inside the range. A piece that starts no later than this entry holds an in-range value, so its largest value is in range.

So the valid starts for a piece ending at the current position are the positions after the latest blocker, up to the latest in-range position. Add that count, which can be zero, and move on.

Walk through `[3, 1, 2, 0, 3]` with `left` 1 and `right` 2:

- Position 0 (3) is a blocker, so nothing counts. Total 0.
- Position 1 (1) is in range. Starts 1 only: 1 piece. Total 1.
- Position 2 (2) is in range. Starts 1 and 2: 2 pieces. Total 3.
- Position 3 (0) is below `left`, so the in-range position stays at 2. Starts 1 and 2 still count: 2 pieces. Total 5.
- Position 4 (3) is a blocker, so nothing counts. Total 5.

The answer is 5. The walk is one pass with two positions kept: O(n) time, O(1) space.
