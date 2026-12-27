## Slide a window over the surplus

What's hard here: there are many stretches to choose from, and many ways to overwrite each one.

The simplest way tries every stretch. We never need to try the overwrites, because counting the letters outside is enough, as we'll see. Still, 100,000 letters have about 5 billion stretches. That is O(n²) work, which is too slow.

### What the stretch must hold

Start with the letters that appear too often. Each letter's fair share is `n / 4`. Letters outside the stretch stay as they are. So every copy above the share must lie inside the stretch, where it can be overwritten.

The picture below counts each letter of `s = QWWWQRQQ`. Watch the last column: only a number above zero asks anything of the stretch.

<figure data-figure="extras"></figure>

So the stretch must hold at least two `Q`s and one `W`. Holding them is also enough. The picture below overwrites one such stretch.

<figure data-figure="refill"></figure>

Outside the stretch, no letter is above its share. So each letter can be topped up to its share. The top-ups fill the stretch exactly, because the four shares add up to `n`.

Now the overwriting is gone from the problem. We want the shortest stretch that holds every extra copy.

### Grow, then shrink

The insight: when a stretch holds every extra, its counts are still good after we drop a letter from its left. So shrink it for as long as it works, and never count from nothing.

Keep a window from `left` to `right`, and count the over-used letters inside it. Take in one letter on the right. While the window holds every extra, record its length and drop its left letter. This technique is called a sliding window.

In the picture below, watch the second time the window turns green. It has two `W`s to spare, so it shrinks twice and still works.

<figure data-figure="window"></figure>

### Why nothing is missed

The picture below runs the same code beside a grid of every stretch. Each step settles one column.

<figure data-figure="settled"></figure>

A window that lacks a copy settles everything inside it, since a shorter stretch holds no more. A start that worked is finished, since a later end only makes it longer. So `left` never has to move back.

### The traps

Counts matter, not just which letters are there. In `QWWWQRQQ`, the first `Q` and `W` stand side by side. That pair holds only one of the two extra `Q`s, so 2 is wrong. The answer is 4.

Adding up the extras is wrong too. There are three, but no three neighbouring letters hold them all.

Check for a balanced string first. `RQEWQWER` has no extras, so even one letter counts as holding them all. Without the check, the search reports 1 instead of 0.

### Cost

Each letter enters the window once and leaves at most once. After each move we compare at most four counts. So the time is O(n). The counts cover four letters, so the space is O(1).
