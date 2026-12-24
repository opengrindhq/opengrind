## Sort the letters by their rank in order

The letters must follow a sequence, but not the alphabet's. An ordinary sort knows nothing about `order`.

So turn the custom sequence into numbers. The rank of a letter is its position in `order`. A letter that `order` doesn't have gets `order.length`, which is higher than every position. Then sort the letters by rank.

The picture below runs this on the third example, `order = "rope"` and `s = "hpepyper"`. Watch the numbers appear under `s`, then the sort at the last step.

<figure data-figure="rank"></figure>

It is correct, because a lower rank means an earlier place in `order`. Rank from the first letter, not the last. Counting positions from the end turns the whole answer round, as `order = "gfe"` with `s = "egxfgeq"` shows.

Sorting `n` letters takes O(n log n) time. The ranked letters take O(n) space. At 200 letters this is quick, and it is a sound first answer.

But look at the sorted row again. The blocks came out as `r`, `p`, `e`, exactly as `order` lists them. The sort spent its time working out a sequence we were given.

## Count the letters, then write them in order

`order` already says which letter comes next. The only thing missing is how many copies of it to write.

So read `s` once and count each letter. In the picture below, each letter has a row, and each copy adds a box to it. Notice where the row for `r` sits, although `r` is the last letter read.

<figure data-figure="count"></figure>

Now walk `order` from its first letter. Write each letter as many times as it was counted, as one block. Then add the letters of `s` that `order` doesn't have. The next picture writes the answer.

<figure data-figure="write"></figure>

Sorting by counting copies, with no comparisons, is called counting sort. Here the sequence of the blocks comes from `order`.

### Why it is correct

Blocks are written in the sequence of `order`, and each block holds every copy of its letter. So if `x` comes before `y` in `order`, no `x` can be left to come after a `y`. The other letters go at the end, where they break no rule.

Nothing is lost either. Every letter of `s` is in `order` or it isn't, so it is written in exactly one of the two parts.

Two slips break this:

- Writing each letter of `order` once. On `order = "cba"` and `s = "aabbcc"`, that returns `cba` and loses three letters.
- Stopping when `order` ends. On `order = "dcb"` and `s = "abcdx"`, that returns `dcb` and loses `a` and `x`.

### Cost

Counting reads each letter of `s` once, and so does collecting the other letters. Walking `order` takes at most 26 steps, and all the blocks together hold at most `n` letters. So the whole thing is O(n) time.

The output takes O(n) space. The counts need at most 26 entries, however long `s` is.
