## Compare each tail with the whole string

Each string `t_i` is a tail of `s`: it starts at some position and runs to the end. There are as many tails as letters, and each one may match the front of `s` for a long way.

The simplest way is to score every tail by reading. Count the letters that agree with the front of `s`, stop at the first that differs, and add up the counts.

The picture below does this for `aabaaaba`. Each row is the front of `s`, laid under one tail. Every green cell is a letter that agrees, so the answer is the number of green cells.

<figure data-figure="every-tail"></figure>

This is correct, because every tail is read from its own start. But several columns are green in three rows, so the same letters are read again and again. With one letter repeated 100,000 times, no tail stops early, and that takes about 5 billion comparisons. The cost is O(n²) time and O(1) space.

## Reuse earlier matches with the Z-function

A long match tells us more than one score. Its letters are a copy of the front of `s`, so we already know what they are.

### A position inside a match has a twin

Take a position inside a match. The same place in the front of `s` is its **twin**. The letters after both are the same, for as long as the match lasts. The picture below shows one such pair.

<figure data-figure="twin"></figure>

The twin comes earlier in the string, so its score is already worked out. We can start from that score instead of zero.

### The walk

Go from left to right. Keep the match that reaches furthest right, and call it the **box**. The code stores where it starts, `left`, and the first position after it, `right`. The twin of `i` is `i - left`.

- **The twin's match ends before the box does.** The same letters agree and the same letter differs. Copy the score.
- **The twin's match reaches the end of the box or beyond.** Only the letters inside the box are sure. Start with those, then read on.
- **The position is outside the box.** Nothing is known. Read from the front.

In the picture below, blue cells are known without reading and green cells are read. Compare the columns with the first picture.

<figure data-figure="fill"></figure>

The score of every position, stored in a list, is called the **Z-array**. The method that fills it is the **Z-function**. The answer is the sum of the list. Position 0 is the whole string, so its score is `n`.

### Why it is right

A score is copied only for letters inside the box, and those equal the front exactly. Every letter past the box is read. So no score is a guess.

The cap at the end of the box is the part people forget. The picture below runs a version without it on `aaa`.

<figure data-figure="copied-too-far"></figure>

The last letter's twin has score 2, but only one letter is left. Copying the 2 gives a total of 7 instead of 6.

### Cost

Each read ends in one of two ways. If the letter agrees, the end of the box moves right. It never moves back, so at most `n` reads in the whole run agree. If the letter differs, that position is finished, so at most one read per position differs. That is about 2n reads in all, which is O(n) time. The scores take O(n) space.

The total can be large. For 100,000 equal letters it is 5,000,050,000, which is too big for a 32-bit integer, so add in a 64-bit one.
