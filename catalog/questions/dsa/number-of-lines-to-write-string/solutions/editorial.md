## Fill each line and start the next

Adding up widths is easy. The hard part is knowing where each line ends, because a letter that doesn't fit moves to the next line whole.

The plain way is to measure the line again before each letter. Add up every letter already on it, add the new one, and compare with 100. The narrowest letter is 2 pixels, so a line can hold 50 letters. That is up to 50 additions for each letter, and nearly all of them repeat the one before.

Letters on the line never change, so the line's width so far doesn't either. Keep that one number, `width`, and each letter costs one addition:

`needed = width + w`

Here `w` is the letter's own width. There are two cases:

- **At most 100:** the letter fits, and `width` becomes `needed`.
- **More than 100:** count one more line. The letter is already on it, so `width` becomes `w`, not 0.

The first line is there from the start, so the count begins at 1.

The picture below runs this on the second example, where every letter is 10 wide. Watch the tenth letter, which fits exactly, and the one after it.

<figure data-figure="fill-lines"></figure>

### Why it's correct

Filling each line as far as it goes is called a greedy method. It is safe here because the rules leave no choice. Each letter either fits on the current line or starts the next one, and `needed` tells us which. A finished line never gets another letter, so its width can be forgotten. After the last letter, the two numbers we kept are the answer.

### Why the total isn't enough

It is tempting to add up all the widths and divide by 100. That treats the text as one strip, which can be cut anywhere. The second example even gives the right answer that way, because its first line has no gap.

Now take fifteen letters, each 7 wide. The strip is 105 long, so cutting it leaves 5. But only fourteen letters fit whole. The fifteenth moves over with all its 7 pixels, and the 2 pixels left on line 1 stay empty. So the last line is 7 wide, not 5.

<figure data-figure="total-is-not-enough"></figure>

### Why exactly 100 still fits

Testing `needed >= 100` instead of `needed > 100` starts a new line too early. The picture below makes that mistake on the second example. Watch the last box of line 1.

<figure data-figure="turned-away-at-the-limit"></figure>

### Cost

Each letter takes one lookup, one addition and one comparison, so the time is O(n) for `n` letters. Measuring the line again is O(n) too, since a line never holds more than 50 letters, but it does up to 50 times the additions. We keep only a few numbers, so the space is O(1).
