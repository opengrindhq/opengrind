## Try each number of copies from 1 upward

You choose both the block and the number of copies, and each depends on the other. Fix one of them and the rest is counting.

So fix the number of copies, `x`. Now ask how short the block can be. Dividing the whole length by `x` looks like a shortcut, but letters can't stand in for each other. Each letter has to be shared out on its own.

The picture below tries two copies on the fourth example.

<figure data-figure="one-count"></figure>

The copies are identical. So if a letter appears `c` times in `s`, each copy needs `c / x` of it, rounded up. Add that over all the letters and you have the shortest block for `x` copies. If its length is at most `n`, then `x` works.

Now try one copy, then two, then three, and stop at the first that works. The picture below does this. Each step fills one column.

<figure data-figure="try-each"></figure>

This is correct, because every smaller number was tried first. It always stops, too. When `x` reaches the largest count, one of each letter is enough, and `n` has room for that.

The cost is the number of tries. A string of 100,000 equal letters with `n = 1` takes 100,000 of them. With `m` letters in `s`, counting takes O(m), and each try adds up at most 26 numbers. That is O(m + 26 × max count) time and O(1) space.

## Binary search the number of copies

Add a copy, and no letter's share goes up. So the shortest block never gets longer. If `x` copies are enough, any larger number is enough too. If `x` is too few, so is any smaller number.

The picture below shows the block for every `x`. Watch where the columns first fit inside the orange band, the letters allowed.

<figure data-figure="one-block"></figure>

The numbers split once, into too few and enough, and we want the first that is enough. One try in the middle settles a whole side.

Keep two numbers, `lo` and `hi`, with the answer always between them. Start `lo` at 1 and `hi` at the largest count, which always works. Then try the middle, `mid`.

- If `mid` copies are enough, no larger number is the smallest. Move `hi` onto `mid`, which may be the answer.
- If `mid` copies are too few, so is every smaller number. Move `lo` to `mid + 1`.

Stop when `lo` and `hi` meet. The picture below runs this on the same example.

<figure data-figure="halve-copies"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A number is crossed out for one of two reasons. It is too few, or a smaller number also works. The answer is neither, so it is never crossed out. `mid` is always below `hi`, so each try shrinks the range until one number is left.

### A trap

Rounding down forgets the letters left over. In `three-same-tight`, `s` is `aaa` and the block holds one letter. For two copies, 3 / 2 rounds down to 1, so a block of one `a` seems to be enough. But two copies hold only two of the three. That version returns 2, and the answer is 3.

### Cost

Counting the letters takes O(m). Each try adds up at most 26 numbers, and a range of 100,000 needs about 17 tries. That is O(m + 26 log m) time. Only the 26 counts and a few numbers are kept, so space is O(1).
