## Try every cut

A cut far to the right puts more zeros on the left. It also takes ones away from the right. One cut has to balance the two, and the string doesn't show which.

The simplest way is to try them all. For each cut, count the zeros in the left part and the ones in the right part. Their sum is the score.

The picture below does this for the first example, `10010`. The bar is the cut, and "cut before 1" means it stands before the character at position 1. Every character that scores is green, so the score is the number of green characters in the row.

<figure data-figure="every-cut"></figure>

It is correct, because no cut is skipped. A string of `n` characters has `n - 1` cuts, and each one reads the whole string. That is O(n²) time and O(1) space. At 500 characters it is about 250,000 looks, which is fast enough here. It is also far more work than the question needs.

## Sweep the cut across once

Compare two neighbouring rows of that picture. The bar moves past one character, and that character goes from the right part to the left. Every other character stays on its side, so it scores what it scored before.

<figure data-figure="one-place-right"></figure>

So only the character that is passed matters:

- **It is a `0`.** It scored nothing on the right, and it scores on the left. The score goes up by 1.
- **It is a `1`.** It scored on the right, and it scores nothing on the left. The score goes down by 1.

There is no need to count a row again. Each score comes from the one before it, with one addition or subtraction.

Begin with every character on the right. The score there is the number of ones in `s`. Then move the cut right, one character at a time, and keep the best score. A value carried along like this is called a running total. The code carries its two halves, the zeros on the left and the ones on the right.

In the picture below, watch the green characters and the new score at each step. They always agree.

<figure data-figure="moving-cut"></figure>

### Why nothing is missed

The pass meets every cut from left to right, and each score is exact. So the highest one it keeps is the highest there is.

### The two ends are not cuts

The pass starts from a number that belongs to no real cut, because the left part is still empty. Comparing it with the others is a mistake. On `1100` it is 2, and every real cut scores 1 or 0. The picture below shows it.

<figure data-figure="empty-left"></figure>

The same goes for the other end. Passing the last character would empty the right part, so the loop stops one character early.

### Update first, then score

The passed character has to change sides before the score is read. If a passed `1` is still counted on the right, the score is one too high. On `10` that mistake returns 1, but the answer is 0.

### Cost

One pass counts the ones and one pass moves the cut. Each character takes constant work, so the time is O(n). We keep two counts and the best score, so the extra space is O(1).
