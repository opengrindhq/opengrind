## Count every substring from scratch

What's hard here: a string of 3,000 letters has about 4.5 million substrings. We want to count the good ones without reading them all. Reading them all is still the place to start.

Take every start and every end. Count the letters between them. If the largest count is at least `k`, add one.

The picture below runs this on `aabbb` with `k = 2`. The grid has a cell for every substring: its row is the start, its column the end. Each step fills one row.

<figure data-figure="every-start"></figure>

No substring is skipped, so the count is right. But each one is counted letter by letter, which takes O(n³) time. For 3,000 letters that is about 4.5 billion letter reads. The 26 counts take O(1) space.

Look along any row of the grid. Once a cell is green, the row stays green.

## Move a window of letter counts to the right

Adding a letter never takes a copy of another letter away. So for each start, only one thing matters: the first end where some letter has `k` copies. Every later end works too, and we can count them all with one sum.

If the first good end is at `first_end`, the good ends run from there to the last position. That is `n - first_end` of them.

Finding that end for each start needs no fresh count either. Keep the letter counts of a window, the stretch of the string we are looking at now. For each start:

1. Add letters on the right until one letter has `k` copies, or the string runs out.
2. If a letter has `k` copies, add `n - first_end` to the total.
3. Take the start's own letter out of the counts, and go to the next start.

Watch the purple cell in the picture below. It moves right or stays, and never goes back. Everything green is counted without being read.

<figure data-figure="first-ends"></figure>

The rows add 4, 2, 2, 1 and 0, which makes 9. At start 2 the window already holds two copies of `b`, so nothing is read and the same two ends count again.

A window whose two edges only move forward is called a sliding window.

### Why nothing is missed

Every substring has one start, so it sits in exactly one row. In that row we count exactly the ends from the first good one on.

The right edge never has to go back. Say an end was too early for one start. The next start has one letter less, so it can't have more copies of anything at that end. It is too early there as well.

### Traps

- **Counting one substring for each start.** Many ends can work for one start. On `aabbb` that returns 4, but the answer is 9.
- **Asking for more than `k` copies.** Exactly `k` is enough. On `abca` with `k = 2` that returns 0, but the whole string counts, so the answer is 1.
- **Leaving the old letter in the counts.** On `abcdeaf` with `k = 2`, only start 0 has two copies of `a`. If its `a` is never taken out, every later start seems to work too. That returns 14, but the answer is 2.

### Cost

Each letter joins the window once and leaves it once. Each time we look at the 26 counts to find the largest, which is a fixed amount of work. So the whole pass is O(n) time. The 26 counts are all we store, so it is O(1) space.
