## Try each start position

The needle could begin at almost any position of the haystack. A start can look right for several letters and then fail.

The simplest way is to try every start in order. Lay the needle under the haystack there and compare letter by letter. Stop at the first difference and move on to the next start. If all `m` letters agree, that start is the answer.

The needle has to fit, so the last start to try is `n - m`. Here `n` and `m` are the lengths of the haystack and the needle. A needle longer than the haystack has no start at all, and the answer is -1.

The picture below looks for `cocoa` in `ocococoa`.

<figure data-figure="every-start"></figure>

It is correct, because the starts are tried from the smallest and none is skipped. Stopping one start early is a common slip. It misses `xyz` in `abcxyz`.

There are up to `n - m + 1` starts, and each can compare `m` letters. That is O(n × m) time and O(1) space. With at most 10,000 letters it still finishes, about 25 million comparisons at worst.

The waste is in the picture. Start 1 matched `coco`, then failed. Starts 2 and 3 went back and read the same letters again.

## Failure table and one pass

When start 1 fails, we already know the letters it matched. They are `coco`, the front of the needle. So the needle alone can tell us where the next match could begin.

The end of `coco` is `co`, and the needle also begins with `co`. So the last two letters read can be the first two of a new match. We can keep them and carry on.

### Build the table

We work this out before reading the haystack. For each prefix of the needle, meaning a run of letters from its start, `fail` holds one length. It is the length of the longest shorter prefix that the run also ends with. The picture calls a prefix a front.

Let `k` be that length for the letter before. If the next letter agrees with `needle[k]`, `k` grows by one. If not, `fail[k - 1]` gives the next shorter front to try.

<figure data-figure="table"></figure>

This is the prefix table of the Knuth-Morris-Pratt algorithm, KMP for short.

### Read the haystack once

Now `k` counts the needle letters matched so far. A letter that agrees raises `k`. A mismatch lowers `k` to `fail[k - 1]`, again and again if needed, until the letter agrees or nothing is matched. When `k` reaches `m`, the match began at `i - m + 1`.

In the picture below, watch letter 5. The match breaks there, but the two orange letters are kept.

<figure data-figure="slide"></figure>

### Why nothing is missed

A start between the old one and the new one would need a longer front to fit the letters just read. The table holds the longest, so there is none. Those starts are safe to skip.

Dropping `k` to 0 on every mismatch is the usual mistake. On `ocococoa` it throws away the `co` that begins the real match, and returns -1 instead of 3.

### Cost

Each letter raises `k` by at most one, and each fall lowers it. So there can't be more falls than rises. The table takes O(m) time and the pass O(n), which makes O(n + m) in total. The table takes O(m) space.
