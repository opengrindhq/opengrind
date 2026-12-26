## Count the letters and sweep

The rules always ask for the next letter up or the next letter down, but `s` holds its letters in no useful sequence.

Playing the rules by hand works. For each letter of the result, search everything that is left for the right one. With `n` letters that is up to `n` searches of up to `n` letters each, or O(n²) time. At 500 letters that is at most 250,000 looks, so it would pass. But each search starts from nothing, and copies of one letter are looked at again and again.

Copies of a letter are identical, so where they sit in `s` doesn't matter. Only the number of copies left does. So count each letter once, and keep the counts in alphabet order. Now the next letter up is simply the next count that isn't zero.

Each round has two sweeps. The climb goes from `a` to `z`, and the descent goes from `z` to `a`. Both take one copy of every letter that still has one.

The picture below runs this on the first example, `bbdcca`. Each count is drawn as a pile, one box for each copy left. Watch which piles still have a copy when the climb turns round.

<figure data-figure="sweeps"></figure>

If copies are left after the descent, start another round at `a`. In `ccccbbbaaa`, the four sweeps take `abc`, `cba`, `abc` and then `c`. The descent of the second round takes the last `c`.

### Why it is correct

A climb visits the letters from smallest to largest. So the first letter with a copy is the smallest one left. Each one after it is the smallest that is larger than the letter just taken. A letter is passed only when its count is zero, so no letter is missed. The descent is the same in reverse.

Each sweep takes one copy at most from a letter, because the next letter must be strictly larger or smaller. While any copy is left, the next sweep takes at least one, so the loop always ends.

### Slips to avoid

The first slip is to climb every time and never come back down. The next picture shows it on `aabb`.

<figure data-figure="climb-only"></figure>

Notice that the answer, `abba`, has two `b`s in a row. The descent starts at the largest letter left, even when the climb has just taken that letter.

The second slip is to take one smallest letter, then one largest, and repeat. The last picture shows it on `abbc`.

<figure data-figure="one-each"></figure>

### Cost

Counting reads each letter of `s` once. A round checks 26 counts on the way up and 26 on the way down, and takes at least one letter. So there are at most `n` rounds of 52 checks each, which is O(n) time.

In fact a letter with many copies loses two in each full round. So 500 letters need at most 250 rounds, or 13,000 checks.

The counts take 26 places however long `s` is, so the extra space is O(1). The result itself holds `n` letters.

Sorting `s` first also works, in O(n log n) time. But you would still have to play out the rounds on the sorted letters, so the counts are simpler.
