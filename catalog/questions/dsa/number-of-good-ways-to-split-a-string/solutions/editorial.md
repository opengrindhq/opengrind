## Recount both sides at every cut

One cut is easy to judge: count the different letters on each side and compare. The trouble is that there are `n - 1` cuts, and each one has two sides to count.

The plain way builds two sets at every cut, one for each piece. A set keeps one copy of each letter, so its size is the count we want.

The picture below runs this on the first example. Watch the grid: each cut fills a whole row, because every letter is read again.

<figure data-figure="recount"></figure>

No cut is skipped, so the answer is right. But `n - 1` cuts times `n` letters is O(n²) time. For 100,000 letters that is about 10 billion reads. Copying the two pieces, as Python does here, takes O(n) space.

## Sweep from the right, then from the left

When the cut moves one step right, one letter crosses over. The left piece only gains a letter, so one set can follow it: add the letter and read the size.

The right piece is harder, because it loses a letter. A set can't tell whether another copy of that letter is still there.

So work out the right side from the other end. Walking backwards, the tail of the string only gains letters too. Record its count at each position: `right[j]` is the number of different letters from position `j` to the end.

The picture below shows that first walk. The count goes up only when the letter is new to the tail.

<figure data-figure="tails"></figure>

Now every right count is ready before the first cut is tried. Walk from the start, add each letter to `left`, and compare. After adding position `i`, the right piece starts at `i + 1`, so its count is `right[i + 1]`.

<figure data-figure="compare"></figure>

### Why it is correct

Both walks count exactly what the slow version counts, so each cut gets the same verdict. The second walk stops one letter before the end, so the right piece is never empty.

A tempting shortcut is to count the whole string's different letters and subtract the left count. That fails when a letter is on both sides. In `aabb`, the first cut leaves `a` and `abb`. The total is 2, so subtracting gives 1 for the right piece, but it holds 2 different letters.

### Cost

Each walk reads a letter once and does constant work with it, so the time is O(n). The counts in `right` take O(n) space. The sets never hold more than 26 letters. The C++ and Java versions keep each set as a bit mask, one bit for each letter.
