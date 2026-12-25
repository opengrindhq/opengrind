## Build every sorted string

There are 5ⁿ strings of `n` vowels, and most of them are out of order. We need a count that leaves those out.

The simplest way is to build only the good ones. Pick a first letter. Then add a letter that is the same as the last one or later, until the string has `n` letters. Each finished string adds one to the count.

The picture below does this for two letters. Each step takes one first letter and fills its row of the grid. The crossed-out strings step back in the alphabet, so they are never built.

<figure data-figure="by-first"></figure>

This is correct. Every string in order has one first letter, one second letter and so on, so it is built exactly once.

The trouble is that we build every string just to count it. Length 2 has 15 of them, and length 50 has 316,251. Counting the shorter strings on the way, that is about 3.5 million calls. It still passes here, but the work keeps growing quickly with `n`.

There are about C(n+5, 5) calls, so the time is O(C(n+5, 5)). The recursion goes `n` deep, which is O(n) space.

## Five running counts

Look at `au`, `eu` and `uu`. Their first letters differ, but the next letter can only be `u` for all three. What may follow depends on the last letter alone.

So we don't need the strings. We need how many end in each vowel, which is five counts.

The picture below reads the same grid by column, one column for each last letter. Watch which one-letter strings turn blue. A string can take a new vowel when it ends in that vowel or an earlier one.

<figure data-figure="by-last"></figure>

Each column takes every string the column before it took, plus one more group. So one total, carried from left to right, gives all five new counts.

Now do it again for each extra letter. The next picture goes to three letters with counts only. Each new count is the count on its left plus the count above it.

<figure data-figure="totals"></figure>

The answer is the last row added up: 1 + 3 + 6 + 10 + 15 = 35. Keeping counts for a shorter length and building the next from them is called dynamic programming.

### Why nothing is missed

Take any string in order and remove its last letter. What is left is a shorter string in order, and it ends at or before the letter we removed. So it was counted in exactly one blue cell. Each string has one last letter, so no string lands in two columns.

One slip breaks this. Suppose you write new counts over the old ones, and add up the row again for each vowel. Then you add new counts as if they were old. For `n = 3` that gives 80, not 35. Carry one total instead, and read each old count before you write over it.

### A formula, and its trap

A string in order is fixed by how many times it uses each vowel. That makes the answer C(n+4, 4), the number of ways to choose 4 things from `n + 4`. Work it out in integers: multiply the four numbers from `n + 1` to `n + 4`, then divide by 24.

Floating-point logarithms are not safe here. For `n = 6` they give a hair under 210, and cutting off the fraction returns 209.

### Cost

There are `n - 1` new rows of five counts, so this is O(n) time. Only one row is kept, so it is O(1) space.
