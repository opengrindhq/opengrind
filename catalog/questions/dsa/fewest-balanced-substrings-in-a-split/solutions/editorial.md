## Count every piece from scratch

A longer piece saves cuts, so it is tempting to take the longest balanced piece at the front each time. But that piece can use up letters the rest needed. The picture below tries it on `aabab`. It ends with three pieces, though `a` and `abab` would do.

<figure data-figure="longest-first"></figure>

So we can't pick a first piece by its length. We have to compare plans. Every plan has a last piece, and the letters in front of it are a shorter string. If we know the fewest pieces for that shorter string, this plan takes one more.

Let `best[end]` be the fewest pieces for the first `end` letters. `best[0]` is 0, because no letters need no pieces. For each `end`, try every place the last piece could start. Count its letters. If they all appear equally often, the plan takes `best[start] + 1` pieces. Keep the fewest.

The picture below runs this on the fourth example, `aaba`. Watch the last box: `ba` is a better last piece than a single `a`.

<figure data-figure="last-piece"></figure>

Every possible last piece is tried, and each one reads a box that is already final. So no plan is missed.

The slow part is the counting. A string of 1,000 letters has about 500,000 pieces, and counting each from scratch reads about 167 million letters. That is O(n³) time. The boxes take O(n) space.

## Extend from each start with letter counts

The pieces `a`, `aa`, `aab` and `aaba` all start at the same place. Each is the one before it plus one letter. So fix the start, and add letters one at a time. Only one count changes each time.

That leaves the test. Looking through all the counts after every letter would be extra work. Two numbers are enough: how many different letters the piece has, and the largest count.

Stack each letter in its own column. The stacks fit inside a block that is `distinct` wide and `most` high. The picture below shows two such blocks, from the third example.

<figure data-figure="full-block"></figure>

No column is taller than `most`. So the piece has `distinct × most` letters only when every column reaches the top, and then all the counts are equal. If even one letter falls short, the piece is shorter than that. So the piece is balanced exactly when `distinct × most` equals its length.

Now run it on `aaba` again. In the picture below, the grid fills along its rows instead of down its columns, because all the pieces from one start come together.

<figure data-figure="grow"></figure>

### Why each box is ready in time

When we start growing from `start`, we read `best[start]`. Every piece that ends just in front of `start` began further left, so it has already been tried. That makes `best[start]` final.

Working out the best answer for each prefix, and building longer ones from shorter ones, is called dynamic programming.

### A test that looks right

Checking only that the length divides evenly by the number of different letters is not enough. `aaab` has 4 letters and 2 different ones, and 4 divides by 2. But the counts are 3 and 1. That mistake returns 1 on `aaab`, and the answer is 2.

### Cost

There are about `n² / 2` pieces, and each takes constant work: one count, two numbers and one comparison. So this is O(n²) time. The boxes take O(n) space, and the counts are always 26 numbers.
