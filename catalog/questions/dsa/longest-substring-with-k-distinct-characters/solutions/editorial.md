## Grow a substring from every start

What's hard here: a longer substring is better, but only until one letter too many comes in. You don't know where the best one starts.

So try every start. Read letters until there are `k` different ones. Keep reading until a new letter makes one too many. The length just before that is the longest from this start.

The picture below does this on the first example, with `k = 2`. The grid has a cell for every substring: its row is the start, its column the end. Each step fills one row.

<figure data-figure="starts"></figure>

Every row has the same order: too few, then exactly `k`, then too many. That is because a longer substring keeps every letter it had. So the last blue cell in a row is the longest from that start, and the longest of those is the answer.

But each start can read almost the whole string again. That is O(n²) time. With 100,000 letters it can be billions of reads, which is too slow. The set of letters seen never holds more than 26, so the space is O(1).

## Grow, shrink, measure when exact

The insight: once a start has too many different letters, reading further never fixes it. So that start is finished, and we never go back to it.

Keep a window, the substring from `left` to `right`. Also keep `counts`, a map from each letter in the window to how many copies it holds. The number of entries is the number of different letters.

1. Move `right` one place and count its letter.
2. While `counts` has more than `k` entries, lower the count of the letter at `left` and move `left` on. Remove an entry when its count reaches 0.
3. If `counts` has exactly `k` entries, compare the window's length with the best.

This technique is called a sliding window.

In the picture below, each step settles a whole column: every substring with the same end. Watch the first step, where the window holds too few and is not measured. Then watch the last `a` arrive: `left` must pass both `b`s before the window is good again.

<figure data-figure="window"></figure>

### Why nothing is missed

Look at one column once `left` has moved. Every start before `left` has too many different letters. So the window is the longest substring ending there that doesn't have too many.

- **It holds exactly `k`.** Then nothing longer that ends there counts, and this is the one to measure.
- **It holds fewer than `k`.** A later start only drops letters, so it can't hold more. Nothing that ends there counts.

### The trap: measuring every window

Leave out the check in step 3 and the code finds the longest substring with at most `k` different letters. The picture below runs that on `s = "aaaa"` with `k = 2`.

<figure data-figure="unchecked"></figure>

It returns 4, but the answer is 0. This mistake hides well. `left` stops as soon as the window is back to `k`, so a window that has reached `k` different letters never has fewer again. The missing check shows only when the whole string has fewer than `k` different letters. Test that case.

Another slip is to start a new window at the letter that breaks the old one. On `s = "xaabbbcx"` with `k = 2` that returns 4. The answer is 5, `aabbb`, and it starts before the `b` that broke the window. Drop only what you must.

### Cost

There is a loop inside a loop, but `left` only moves forward. Each letter joins the window once and leaves it at most once. That is O(n) time. The map holds at most 26 letters, so it is O(1) space.
