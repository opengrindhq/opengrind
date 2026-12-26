## Check every number below n

It is easy to go from `x` to its total, which is `x` plus its digit sum. This question asks for the way back, and no simple formula gives it.

So we try numbers. A digit sum is at least 1, so `x` must be smaller than `n`. The brute force checks every `x` from 1 to `n - 1` and keeps those whose total is `n`. We say such an `x` lands on `n`.

This never misses an answer, but `n` can be a trillion. That means a trillion numbers to check, with up to 12 digits to add for each. The time is O(n log n), because the digit count grows like log `n`. The extra space is O(1), besides the answers.

Binary search doesn't help, because totals don't always grow with `x`. The total of 209 is 220, but the total of 210 is only 213.

## Check only the window just below n

If `x` lands on `n`, then `n - x` is exactly the digit sum of `x`. Call this distance the gap. A digit sum is small, so the gap is small too.

How big can it be? Since `x` is smaller than `n`, it has no more digits than `n`. Each digit is at most 9. So the gap is at most 9 × the digit count of `n`, and only the numbers that close to `n` need checking. That range is our window.

The picture below runs the second example, `n = 101`. Watch the grey cells: those are the numbers we never check.

<figure data-figure="window"></figure>

Only 27 numbers were checked in place of 100. For a trillion, which has 13 digits, the window holds 117.

### Why it's correct

An `x` below the window is further from `n` than any digit sum can reach, so its total stops short of `n`. Skipping it loses nothing. Every `x` inside the window is checked by the rule itself. We go through them in increasing order, so the answers come out sorted.

### The mistakes to avoid

**A window of nine numbers.** One digit is at most 9, but a digit sum can be far bigger. The picture below makes this mistake on `n = 218`.

<figure data-figure="nine-below"></figure>

**Stopping at the first answer.** Two numbers can have the same total. For `n = 103`, both 92 and 101 land. Code that stops early returns only 92.

**Starting below 1.** For `n = 2`, the window would start at 2 - 9 = -7. Only positive numbers count, and Python code that splits "-7" into digits crashes on the minus sign. So we start at 1 instead.

**Returning an empty list.** For `n = 1`, there is nothing to check, so no `x` lands. The answer must then be `[-1]`.

### Cost

Let `d` be the digit count of `n`. The window holds at most 9 × `d` numbers, and each has at most `d` digits to add. So the time is O(d²), which is the same as O((log n)²). For a trillion, that is about 1,500 small steps. The extra space is O(1), besides the answers.
