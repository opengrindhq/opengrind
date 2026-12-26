## Remove one pair, then search again

Some of the letters that must go don't touch at first. In `CACDBD` the only pair is the `CD` in the middle. The `A` and the `B` touch once it is gone, and then the outer `C` and `D` do.

The simplest way does what the question says. Search from the first letter for an `AB`, or for a `CD` when there is no `AB`. Remove it and search again. Stop when a search finds neither.

The picture below runs this on `CACDBD`. Watch which letters touch after each removal.

<figure data-figure="search-again"></figure>

It gives the right length, because the order of the removals doesn't matter. `AB` and `CD` share no letter, so two pairs never compete for one. Removing one pair never breaks another.

The waste is in the searches, which read the same letters again. A string of n letters can lose n / 2 pairs, and each search can read up to n letters. That is O(n²) time, with O(n) space for the shortened copies. For 100 letters it is at most 51 searches, so it is fast enough here.

## One pass over the letters

A removal brings only two letters together. The left one is the last letter we kept. The right one is the next letter we read.

So read the string once, and compare each letter with the last one kept:

1. If the two make `AB` or `CD`, both go. The letter kept before them is last again.
2. If not, or if nothing is kept, the new letter is kept.

We add and remove letters only at one end, so the kept letters form a stack. Its top is the last letter kept. The answer is the size of the stack at the end.

The picture below reads the same string. Watch the `B`: the `CD` is gone by then, so the `A` is on top, waiting for it.

<figure data-figure="one-pass-top"></figure>

### Why it is correct

After each letter, the stack holds what is left of the letters read so far, with no pair in it. The next letter touches only the top, so no other kept letter can pair with it. Removing a pair at once is safe, because the order doesn't matter.

Letters that stay really are stuck. No pair starts with `B`, `D` or any letter from `E` to `Z`. Once one of those is kept, nothing later can remove it, or reach the letters under it. The second example shows this with a `B`.

<figure data-figure="stuck-for-good"></figure>

Order inside the pair counts too. `BA` is not a pair, so both of its letters stay.

### The trap: never looking back

It is tempting to compare each letter only with the next one in the string. When they pair up, skip both and carry on. But a removal can bring a kept letter and the next letter together, and this version never compares them.

<figure data-figure="never-looks-back"></figure>

Counting the pairs in the original string and subtracting two for each fails the same way. It finds one pair in `CACDBD` and returns 4, but the answer is 0.

### Cost

Each letter goes on the stack at most once and comes off at most once, so this is O(n) time. When nothing pairs up, the stack holds every letter: O(n) space.
