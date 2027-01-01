## Try each count from the largest down

Deleting one letter of `s` may hurt `p`, or it may not. Even when the letter was part of `p`, another copy further along may do the same job. So we can't judge a listed index by itself. We have to delete a whole group and look for `p` again.

Start with one count, `k`. Mark the first `k` listed indices as deleted. Then read `s` from left to right, keeping `j`, the number of letters of `p` found so far. A deleted letter is passed over. A letter that isn't `p[j]` is passed over too. When a letter that remains matches `p[j]`, take it and move on to the next letter of `p`.

Taking the first match is always safe. Waiting for a later copy would only leave less of `s` for the rest of `p`.

The picture below walks a small case: `s = "bacab"`, `p = "ab"` and `removable = [1, 4]`. The first row of letters has both indices deleted. The second has only index 1 deleted. Watch which `a` gets used.

<figure data-figure="one-check"></figure>

Now use that check on every count. Begin by deleting everything listed, and put one letter back each time the check fails. The first count that passes is the largest, so it is the answer. The picture below does this on the last example. It needs five checks to get from 7 down to 3.

<figure data-figure="each-count"></figure>

This never goes past zero, because `p` is in `s` when nothing is deleted.

One check reads up to `n` letters, where `n` is the length of `s`. With `m` listed indices there can be `m + 1` checks, so the time is O(n · m). With 100,000 letters and nearly as many indices, that is about 10 billion reads. The marks for deleted letters take O(n) space.

## Binary search on the count

The slow version learns very little from each check. It rules out one count and moves to the next.

But look at what a failed check really says. Deleting 5 removes the same letters as deleting 4, and one more. If `p` can't be found after deleting 4, taking away more letters won't bring it back. So every count from 4 up fails.

It works the other way too. If `p` is found after deleting 2, putting a letter back leaves that match in place. So every count below 2 works.

The counts that work therefore sit together at the bottom, and the counts that fail sit above them. We want the last one that works. Check the count in the middle, and one side is settled at once. Halving the range this way is called binary search.

Keep `low`, a count known to work, and `high`, the largest count that could still be the answer. Check `mid` between them:

- If `mid` works, the answer is `mid` or more, so `low` moves to `mid`.
- If `mid` fails, the answer is below it, so `high` moves to `mid - 1`.

The picture below runs this on the same example. Watch the counts get crossed out a block at a time. Three checks do the work of five.

<figure data-figure="halve-counts"></figure>

### Why nothing is missed

`low` only ever moves onto a count that passed the check. Every count above `high` has failed, or is larger than one that failed. When the two meet, that count works and nothing above it does.

### Where it goes wrong

`high` must start at the full length of `removable`, because deleting everything listed may be fine. On `s = "abcbc"`, `p = "ac"` and `removable = [1, 3]`, both can go and the answer is 2. Starting `high` one lower returns 1.

`mid` must round up. With `low = 0` and `high = 1`, rounding down gives `mid = 0`. Zero works, so `low` moves to 0, where it already was, and the loop never ends.

### Cost

Each check halves the counts that are left, so there are about log m checks. Each one reads `s` once. The time is O(n log m). For 100,000 letters that is at most 17 checks instead of 100,000. The marks for deleted letters take O(n) space.
