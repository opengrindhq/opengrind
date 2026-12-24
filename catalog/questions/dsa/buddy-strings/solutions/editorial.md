## Check the mismatched positions

We must swap exactly once, and we don't know which two positions to pick.

The plain way is to try them all: swap two positions, compare the result with `goal`, swap back. Strings of 20,000 letters have about 200 million pairs of positions. Each pair may need a compare of all 20,000 letters. That is O(n³) time, far too slow.

A swap changes only the two positions it picks. So the positions where `s` and `goal` differ tell us which swap to make, if any swap can work. Different lengths are settled first: a swap never changes the length, so the answer is `false`.

### When the strings differ

Walk both strings together and write down each position that differs. The picture below does this on the first example. Watch the small box at the last step: it sets the letter the swap brings over the letter `goal` wants.

<figure data-figure="crossing"></figure>

With two positions on the list, only one swap is worth checking. Any other swap leaves at least one of the two wrong. The letters must cross over: each one must be what `goal` wants at the other position.

Counting to two is not enough. Next, `stone` and `stopr` also differ at two positions, but the swap brings the wrong letters.

<figure data-figure="no-crossing"></figure>

Three differences are too many for one swap, so the walk can stop at the third. That holds even when both strings have the same letters, as `abcd` and `bcda` do.

<figure data-figure="too-many"></figure>

One difference is never enough. Swapping two different letters changes two positions, and swapping two equal letters changes none. So `ab` can't become `ac`.

### When the strings are equal

Now the list is empty, but we still have to swap. The swap must leave `s` as it is, so it must pick two equal letters. The question becomes: does any letter appear twice in `s`?

Keep a set of the letters seen so far, and ask it about each new one. The picture below runs this on `hatch`, the fourth example.

<figure data-figure="same-letter"></figure>

If every letter is new, no swap works. Returning `true` for all equal strings is the common mistake, and `prism` catches it.

<figure data-figure="all-different"></figure>

### Why nothing is missed

The number of differences is zero, one, two or more. For zero, only a swap of equal letters helps. For two, only one swap can help, and we check it. For one, and for three or more, no swap can help. So every pair of strings of the same length falls into a case we have settled.

### Cost

The first walk looks at each position once. When the strings are equal, a second walk looks at each letter at most once. Together that is O(n) time.

The list never holds more than three positions. The set never holds more than the 26 lowercase letters. So the extra space is O(1).
