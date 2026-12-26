## Check every substring

What's hard here: there are far too many substrings to check one by one, and only some hold exactly `k` different letters.

The direct way tries every start. Grow the substring one letter at a time, and keep a set of the letters seen. Add one to the count whenever the set holds exactly `k` letters. Once it holds more, stop: every longer substring holds those letters too.

The picture below does this on `aabbc` with `k = 2`. The grid has a cell for every substring: its row is the start, its column the end. Each step settles one row.

<figure data-figure="every-start"></figure>

No substring that could count is skipped, so the answer is right. But the stop may never come. With 100,000 copies of one letter and `k = 1`, all 5 billion substrings are checked, one by one. That is O(n²) time. The set never holds more than 26 letters, so the space is O(1).

To be fast, we must count many substrings in one step.

## Count many substrings at each step

"Exactly `k` letters" is awkward to count, but "at most `k`" is easy. Take a substring with at most `k` different letters and cut some off its front. That never adds a new letter, so what is left still fits.

So fix the end, `right`, and find the earliest start that fits, `left`. Every start from `left` to `right` fits too. That is `right - left + 1` substrings, the width of the window, counted in one step.

For each letter that joins at `right`:

1. Raise its count in the window.
2. While the window holds more different letters than the limit, drop the letter at `left` and move `left` on. Forget a letter once its count is 0.
3. Add the window's width to the total.

This is a **sliding window**. Counting at most `k` counts too much, though: a letter alone also has at most 2 different letters. So we run it again with the limit `k - 1`, and subtract:

**exactly k = (at most k) − (at most k − 1)**

The picture below makes both passes over one grid. The first tints one column a step. The second crosses out the substrings with too few letters. Watch what stays blue with no cross.

<figure data-figure="two-passes"></figure>

The first pass counts 13 and the second 7, so the answer is 6.

### Why nothing is missed

`left` moves only when the window holds too many different letters. Growing to the right never removes a letter, so a start that failed can never fit again. `left` is therefore always the earliest start that fits.

Everything the second pass counts was also counted by the first. So the subtraction removes exactly the substrings with fewer than `k` letters.

When `k` is 1, the second limit is 0. No substring has 0 letters, so that pass returns 0. When `k` is more than the number of different letters in `s`, both passes count every substring and the answer is 0.

### The trap: adding one for each end

It is tempting to use one window and add one whenever it holds exactly `k` letters. The picture below runs that on `aaa` with `k = 1`.

<figure data-figure="one-per-end"></figure>

The code returns 3, but the answer is 6. It counts one start for each end, when several starts can work.

### Cost

In each pass a letter joins the window once and leaves at most once. Two passes are still O(n) time. The counts cover at most 26 letters, so the space is O(1). The total can pass 5 billion, so C++ and Java need a 64-bit integer.
