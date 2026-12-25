## Remove the first bad pair, then scan again

Some of the letters that must go are not side by side at first. In `aAbcCBd` the `b` and the `B` stand apart. They become neighbours only when the `cC` between them is gone.

The simplest way does what the question says. Scan from the first letter, remove the first bad pair, and scan again. Stop when a whole scan finds none.

The picture below runs this on `aAbcCBd`. Watch the second scan: it goes by the `b`, and then a removal behind it gives that `b` a new neighbour.

<figure data-figure="scan-again"></figure>

The result is right, because every removal is allowed and the order doesn't matter. The waste is in the scans, which read the same letters again.

Take 50 small `a`'s followed by 50 capital ones. Only the middle pair is bad, and each removal makes the next one. That takes 51 scans and 1,275 comparisons for 100 letters. A string of n letters can lose n / 2 pairs, and each scan can read up to n letters. So this is O(n²) time, with O(n) space for the shortened copy.

## Keep the survivors on a stack

A removal makes only two letters neighbours. The left one is the last letter we kept. The right one is the next letter we read.

So read the string once, and compare each letter with the last one kept:

1. If they are the same letter in different cases, both go. The letter kept before them is last again.
2. If not, or if nothing is kept, the new letter is kept.

We add and remove letters only at one end, so the kept letters form a stack. Its top is the last letter kept.

The picture below reads the same string. Watch the `B`: the `cC` is gone by then, so the `b` is on top, waiting for it.

<figure data-figure="one-pass-kept"></figure>

### Why it is correct

After each letter, the stack holds what is left of the letters read so far, with no bad pair in it. The next letter stands beside the top, so the top is the only letter it can pair with. Removing the pair at once is safe, because any order leaves the same string.

### Same letter, same case

The test has two halves: the letters match when you ignore case, and they are not the same character. Leave out the second half and `aa` disappears, though it is not a bad pair. In `aabBA` the two small `a`'s both stay, until the `A` takes the second one.

<figure data-figure="same-case"></figure>

### The trap: never looking back

It is tempting to read once and compare each letter only with the next one in the string. When they are a bad pair, skip both and carry on. But a removal can give a letter you already kept a new neighbour, and this version never checks it.

<figure data-figure="never-looks-back"></figure>

### Cost

Each letter goes on the stack at most once and comes off at most once, so this is O(n) time. When no pair is bad, the stack holds every letter: O(n) space.

With at most 100 letters, both approaches are fast enough here. The stack is still the one to give: it is shorter, and it works for any length.
