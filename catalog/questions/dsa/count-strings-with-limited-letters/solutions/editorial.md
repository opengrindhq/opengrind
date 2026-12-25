## Try every string

One string is easy to judge: count its b's and its c's. The hard part is how many strings there are. Each place has three choices, so `n` letters make 3^n strings.

The simplest way is to try them all. Build each string, count its b's and c's, and keep it if both counts are within the limits.

The picture below does this for the second example, `n = 4`, one first letter at a time. On the last step, compare the lines `ab` and `ba`.

<figure data-figure="every-string"></figure>

It is correct, because every string is built and judged once. But 40 letters already make over 10^19 strings, and `n` can be 3000. The time is O(n · 3^n), and the space is O(n) for the string being judged.

## Count by b's and c's

`ab` and `ba` are different strings, yet exactly the same endings are allowed after both. To judge the next letter, we never need the letters already written. We need two numbers:

- **How many b's are there?** 0 or 1, because a second one breaks the limit.
- **How many c's are there?** 0, 1 or 2, because a third one breaks it.

That makes two times three, so six groups. We keep one count for each group and never build a string. In the picture, each count has its own box.

Adding a letter moves a whole group at once:

- **An a** is always allowed, and the string stays in its box.
- **A b** is allowed only when there is none yet. The string moves one line down.
- **A c** is allowed only when there are fewer than two. The string moves one box right.

The picture below adds four letters. The left grid holds the old counts, and the right one is filled from it. Watch each blue sum: an old count that stayed, plus the one on its left. On the one-b line, a b may already have put some there, so add those too.

<figure data-figure="six-counts"></figure>

The six counts end at 1, 4, 6, 4, 12 and 12. They add up to 39, the same as trying all 81 strings.

This is dynamic programming: each letter's counts are worked out only from the counts before it. The six groups are often called states.

### Why it is correct

Take the last letter off a valid string. What is left has no more b's or c's than before, so it is valid too. It was counted once, in one box, and adding the letter back gives one move. So every valid string is counted, and none is counted twice.

The exact count passes 1000000007 once `n` reaches 1260. Take each sum modulo that number. We only ever add, so the final remainder is still right.

Three slips break it:

- **Adding into the old counts.** A letter just added is then read as an old one, and moved again. In this loop order, even `n = 1` gives more than 3. Fill a new grid for each letter.
- **Leaving out the modulo.** Short strings still pass. At `n = 2000` the exact count is 4000003001, but the answer is 2973.
- **Using another modulus.** 1000000009 looks close, but gives 2965 at `n = 2000`.

### Cost

Each letter passes on six counts, to at most three boxes each. That is the same work every time, so the time is O(n). Only two grids of six counts are kept, so the space is O(1).
