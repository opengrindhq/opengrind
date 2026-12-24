## Try every start

What's hard here: many stretches overlap, and you don't know where the longest one begins. The direct answer is to try every start.

From each start, grow the stretch one letter at a time. Keep a set of the letters seen. Stop when a third letter turns up, and keep the longest length so far.

The picture below does this on the last example, `abacaad`. The grid has a cell for every stretch: its row is the start, its column the end. Each step settles one row.

<figure data-figure="every-start"></figure>

The answer is right, because a stretch with three different letters stays broken however far you extend it. Stopping there skips nothing that fits.

But it is slow when long stretches fit. Take 100,000 letters that are all `a` or `b`. Every start then runs to the end, which is about 5 billion steps. That is O(n²) time. The set never holds more than three letters, so it is O(1) space.

The waste is in the overlap. Start 1 reads the same letters start 0 has just read.

## Slide a window

The insight: when a third letter breaks a stretch, you don't have to start again. Drop letters from its left end, only until two different letters remain, and keep the rest.

Call the stretch we keep the window. It runs from `left` to `right`. A map called `counts` holds how many copies of each letter are inside it. So the number of entries is the number of different letters.

Which letter leaves? Not always the first one. The picture below shows only the drops. Watch the count of `a`: dropping one `a` doesn't help while another is still inside.

<figure data-figure="make-room"></figure>

Now the whole pass. For each `right`:

1. Count the new letter.
2. While `counts` has three entries, lower the count of the letter at `left` and move `left` on. Remove an entry when its count reaches 0.
3. Compare the window's length with the best.

In the next picture, each step settles a whole column of the grid: every stretch with the same end.

<figure data-figure="window"></figure>

This technique is called a sliding window.

### Why nothing is missed

`left` stops at the first start that fits. Every earlier start holds three different letters, and going further right never fixes that. Every later start gives a shorter stretch. So the window is the longest stretch that fits for each end, and the longest window is the answer.

### The trap: starting again at the third letter

It is tempting to begin a new stretch at the letter that broke the old one. Here is that code on the same string.

<figure data-figure="restart"></figure>

It returns 3, but the answer is 4. The `a` just before `c` was still useful, and the code threw it away. On `abcbbb` the same mistake returns 4, and the answer is 5.

Another slip is to keep a set of letters instead of counts. The code then forgets a letter when one copy leaves, even if another copy is still inside. On `ccaabbb` that returns 6 instead of 5.

### Cost

There is a loop inside a loop, but `left` only moves forward. Each letter joins the window once and leaves it at most once. That is O(n) time. The map never holds more than three entries, so it is O(1) space.
