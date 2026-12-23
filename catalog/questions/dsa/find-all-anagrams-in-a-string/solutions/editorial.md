## Sort each stretch and compare

What's hard here: a match may hold the letters of `p` in any order, and `p` can have far too many orders to try each one.

But every match is exactly as long as `p`. Call that length `m`, and the length of `s` `n`. So only the stretches of `m` letters matter, and there are `n - m + 1` of them.

To compare without caring about order, sort both sides. Two strings are anagrams exactly when their sorted letters are equal.

The picture below runs this on `s = aabbcaba`, `p = baa`. The grid has a row for each stretch, and each step judges one row.

<figure data-figure="sort-stretches"></figure>

It is correct, because no stretch is skipped. But each one is sorted from nothing. Sorting one takes O(m log m), so the time is O(n × m log m). The sorted copies take O(m) space.

## Count letters in each stretch

Sorting does more than we need. To ignore order, it is enough to know how many of each letter there are. So keep two tallies of 26 counts: `need` for `p`, and `have` for the stretch. When the two are equal, the stretch is a match.

In the picture below, watch the colours in the grid. Blue letters are counted for the first time, orange ones again.

<figure data-figure="count-stretches"></figure>

Stretch 1, `abb`, has both letters of `p` but only one `a`. A check for which letters are there would wrongly accept it.

Counting one stretch takes `m` steps, so the time is O(n × m). With 30,000 letters in `s` and 15,000 in `p`, that is about 225 million letters counted. The tallies have a fixed size, so the space is O(1).

## Slide one window, update two counts

The orange letters show the way out. Two stretches side by side share all but one letter of each. When the stretch moves one place, one letter comes in and one goes out. So its counts can be updated instead of rebuilt.

At each step, add one for the letter that comes in on the right. Once the stretch would be longer than `m`, take one off for the letter just before its start. When the stretch has `m` letters and `have` equals `need`, save its start.

The picture below runs this on the same strings. In the grid, each step reads one letter, in blue, and carries over the rest, in grey.

<figure data-figure="slide"></figure>

This is called a sliding window, here one of fixed length.

### Why nothing is missed

After each step, `have` holds the counts of exactly the stretch from `start` to `end`: every letter that came in and hasn't gone out. The stretch stops at every start from 0 to `n - m`, and is compared at each one. A match doesn't end the scan, because another may follow or even overlap it.

### The traps

- **The last stretch.** It starts at `n - m`, and that start counts. On `s = xyzab`, `p = ab`, a loop that stops one short misses the only match, at 3.
- **The letter that goes out.** It sits just before the new start, at `end - m`, not at the start itself.
- **A long `p`.** If `p` is longer than `s`, there is no stretch at all, so return an empty list at once.

### Cost

Counting `p` takes `m` steps, and `m` is at most `n` once that check has passed. Each letter of `s` comes in once and goes out at most once. Comparing two tallies takes at most 26 steps, however long the strings are. So the time is O(n). Besides the answer, only the two tallies are stored, so the space is O(1).
