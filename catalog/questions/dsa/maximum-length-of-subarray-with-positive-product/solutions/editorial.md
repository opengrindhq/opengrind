## Check every run

Pick a starting value and walk right one value at a time. Count the negative values seen so far. A run has a positive product when that count is even. Stop as soon as you reach a zero, because every run that goes past it has a product of zero. Keep the longest run that qualifies.

Trying every start gives O(n²) time and O(1) space. For 100,000 values that is billions of steps, which is too slow.

## Two running lengths

Look at the runs that end at the current value. Two lengths describe them: the longest one with a positive product, and the longest one with a negative product. The next value changes them in one of two ways.

If the value is positive, no sign changes. The positive run grows by one, and the negative run grows by one if it exists.

If the value is negative, the sign flips. The new positive run is the old negative run plus this value, and the new negative run is the old positive run plus this value. A zero ends every run, so both lengths reset to 0.

Walk through `[2, -5, 3, -1, 4]`:

| Value | Positive run | Negative run | Best |
|---|---|---|---|
| start | 0 | 0 | 0 |
| 2 | 1 | 0 | 1 |
| -5 | 0 | 2 | 1 |
| 3 | 1 | 3 | 1 |
| -1 | 4 | 2 | 4 |
| 4 | 5 | 3 | 5 |

The answer is the largest positive length seen, 5. Each value is one step of constant work, so the time is O(n) and the space is O(1).
