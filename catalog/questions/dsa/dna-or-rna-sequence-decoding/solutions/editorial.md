## Cut blocks off the front

A strand is one long run of zeros and ones, with nothing to show where one base ends and the next begins. But we do know where the first block is: at the front.

So read the first three characters for the kind, and cut them off. Now the first base is at the front. Compare those three characters with the five codes, write down the letter, and cut again. Stop when nothing is left.

The picture below runs this on the first example. Each row is one cut. Watch the last column: it counts the characters copied into the new string.

<figure data-figure="cuts"></figure>

It is correct, because every block reaches the front exactly once, in order. What it wastes is copying. A cut usually copies every character that is left. The last block of a long strand is copied once for each cut before it.

For 3,000 characters that is about 1.5 million copied characters. This adds up to O(n²) time. The answer and the copy take O(n) space. At this size it still finishes in time, but the copying does nothing useful.

## Read groups of three

Every block is exactly three wide. So the blocks start at positions 3, 6, 9 and so on, whatever the characters are. We can go straight to each one and leave the string as it is.

The codes help too. Read as binary numbers, `001`, `010`, `011`, `100` and `101` are 1, 2, 3, 4 and 5. So put the letters in one string, in that order: `" ACGTU"`. The blank fills slot 0, which no base uses. Now a block's number is the position of its letter, and no chain of comparisons is needed.

The picture below walks the same strand. The brace marks the block being read and its number. Watch that number pick a slot in the row of letters.

<figure data-figure="walk"></figure>

Taking fixed-size pieces like this is called chunking, and the row of letters is a lookup table.

### Why it's correct

The first block starts at 3 and each block is three wide, so steps of three land on every start and nowhere else. Each block gives one letter, and the letters are added in strand order.

The kind never changes what a code means. T has slot 4 and U has slot 5, so one table serves both.

Two ends need care:

- **The last block.** It starts at `len(s) - 3`, and the loop must still reach it. Stop one block early and `000011` gives `DNA: ` instead of `DNA: G`.
- **No bases.** For `000` the loop never runs. The answer is still `DNA: `, with its colon and space.

### Cost

Each character is read once, so this is O(n) time. The bases take O(n) space in the answer. Beyond that we keep only one block and a table of six characters.
