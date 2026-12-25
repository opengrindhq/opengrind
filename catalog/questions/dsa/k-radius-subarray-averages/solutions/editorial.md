## Add up each window

Finding one average is easy. The hard part is finding up to 100,000 of them without adding the same values again and again.

First, decide which indices have an average at all. A window needs `k` values on each side of its centre. So the first centre that works is `k`, and the last is `n - k - 1`. Every index outside that range stays `-1`.

The simplest method takes each centre in the range and adds up its `2k + 1` values. The picture below does this for the fourth example, with `k = 2`. The grid has one row for each centre. Watch how much of it turns orange: those values were already added for an earlier window.

<figure data-figure="every-window"></figure>

This is correct, because every full window is added up in full. But there can be about `n` centres, and each one costs `2k + 1` additions. That is O(n × k) time, and O(1) space beyond the output. With 100,000 values and `k = 25,000`, it is about 2.5 billion additions.

## Slide a running total

Put two neighbouring windows side by side. They share all but two values: the first of the old window, and the last of the new one. So when the centre moves one place, one value enters on the right and one leaves on the left.

That means only the first full window has to be added up. Keep its total. For each later centre, add `nums[centre + k]` and take off `nums[centre - k - 1]`.

The picture below uses the same list. Watch the green cells: after the first window, each row reads only one new value. The grey values are carried over in the total.

<figure data-figure="slide"></figure>

The total is right at every step. It starts as the sum of the first full window, and each move makes the one change that turns that window into the next. The loop stops when the last value of the list has entered, so no full window is missed.

This method is called a sliding window, here one of fixed size.

Three mistakes are common:

- **Averaging what fits.** Near an end, some of the window is missing. The answer there is `-1`, not the average of the values that exist. In `truncation-trap`, `[1, 2, 3]` with `k = 1`, only index 1 has an average.
- **Losing the first or last full window.** A window that starts at index 0 or ends at the last index still fits. The same test catches this: its only full window touches both ends.
- **A total that is too small a type.** In `full-overflow`, a window holds 22,001 values of 100,000. Its sum is about 2.2 billion, more than a 32-bit integer can hold. In C++ and Java, keep the total in a 64-bit integer.

If `2k + 1` is larger than `n`, no window fits. Return all `-1` before adding anything up.

The first window costs `2k + 1` additions. Each later centre costs one addition and one subtraction. That is O(n) time, whatever `k` is. We keep one total and a few positions, so the space is O(1) beyond the output.
