## Try each letter and every cut

There are two choices here: which letter to delete, and where to cut what is left. Each one is hard to judge without the other.

So try them all. Only a letter that is in `s` can help. Delete one, and call what is left `t`.

Now find the fewest segments for `t`. Any way to cut it ends with some last segment, and the letters before that are a shorter version of the same question. So keep a best plan for the first `i` letters, for each `i`. To fill one, try every start for the last segment. Skip the segments that hold a repeat, and keep the shortest plan. Building answers from shorter versions like this is called dynamic programming.

The picture below does this for each letter of the fourth example. Watch the segment count when `d` goes.

<figure data-figure="every-letter"></figure>

It is correct, because no letter and no cut is skipped. But a string of `n` letters has about `n²/2` segments, and checking one reads all its letters. That is O(n³) time for each letter tried, and at most 26 letters are tried. The plans take O(n²) space. For 100,000 letters it would never finish.

Trying 26 letters is cheap. Trying every cut is what costs so much, so that is the part to replace.

## Try each letter, cut greedily

Look at the plan the table found for `d`. Its first segment, `eb`, stops before an `a` that it could have taken. The picture below moves that cut.

<figure data-figure="wait"></figure>

Moving a cut to the right never hurts. The segment before it grows, and we stop before it would hold a repeat. The segment after it only loses letters, so it can't gain a repeat. If it loses all of them, there is one segment fewer.

So start from any best plan and move each cut right, from first to last. We get the plan where every segment runs as long as it can, with no more segments than before. That is the only plan we need. Taking the longest step each time and never going back is called a greedy method.

### Notice the repeat

Walk `t` once. Keep `start`, where the current segment begins, and `last`, the position where each letter was last seen. A letter repeats in the current segment only if its last copy is at `start` or later. Then we cut before it, and `start` moves to it.

The picture below walks what is left after deleting `b`. Watch position 6: `a` was seen before, but in an earlier segment, so there is no cut.

<figure data-figure="walk"></figure>

The code counts a segment at each cut, when the old one ends. The final segment has no cut after it, so add 1 at the end if `t` is not empty.

### Try all 26 letters

The walk gives 4 segments for `b`. It gives 4, 4, 3 and 4 for `a`, `c`, `d` and `e`, the same counts as the table. The answer is 3.

Don't skip this loop by deleting only the most common letter. Here `b` is the most common, and it needs 4 segments. On `pqpqpqpqprrr`, deleting the most common letter, `p`, gives 6. Deleting `r` gives 5, because it removes a run of equal letters that forced a cut at every step.

The code loops over the whole alphabet. A letter that isn't in `s` leaves the string whole, which can never beat deleting a letter that is there.

### Cost

Each of the 26 letters takes one deletion and one walk, so the time is O(26 n), which is O(n). The string that is left takes O(n) space. The last positions take at most 26 entries.
