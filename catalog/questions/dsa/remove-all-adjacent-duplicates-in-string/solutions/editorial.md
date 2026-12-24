## Rescan until nothing cancels

Some of the letters that must go are not side by side at first. In `mnnmpq` the two `m`'s stand apart. They become neighbours only when the `n`'s between them cancel.

The simplest way is to do what the question says. Read the string from left to right and drop every equal pair you meet. Then read what is left again. Stop when a whole pass cancels nothing.

The picture below runs this on `mnnmpq`. Watch the `m`'s: the first pass brings them together, but it takes the second to see them.

<figure data-figure="pass-after-pass"></figure>

It is correct, because every cancel is allowed and the order doesn't change the result. But each pass reads the whole string that is left, and it may cancel only one pair. Take 50,000 letters with no equal neighbours, followed by the same letters backwards. That takes about 50,000 passes. So this is O(n²) time, with O(n) space for the shortened copy.

## Keep a stack of kept letters

When a pair cancels, only the letters on its two sides become neighbours. The left one is the last letter we kept. The right one is the next letter we read.

So read the string once, and compare each letter with the last one kept:

1. If they are equal, both go. The letter kept before them is last again.
2. If they differ, or nothing is kept, the new letter is kept.

We add and remove letters only at one end, so the kept letters form a stack. Its top is the last letter kept.

The picture below reads the same string. Watch the second `m`: the `n`'s are gone by then, so the first `m` is on top, waiting for it.

<figure data-figure="kept-on-stack"></figure>

### Why it is correct

After each letter, the stack holds exactly what is left of the letters read so far. No two neighbours on it are equal. The next letter stands beside the top, so that is the only letter it can cancel with. Cancelling at once is safe, because any order gives the same string.

An equal letter lower down doesn't count. In `aba` nothing cancels, because the `b` still stands between the two `a`'s.

### A pair is exactly two

In `xyyyz` there are three `y`'s in a row. The first two cancel. The third finds `x` on top, so it stays.

<figure data-figure="three-in-a-row"></figure>

### The trap: comparing with the string

It is tempting to compare each letter with the one just before it in the string, and drop it when they are equal. That goes wrong twice. The first letter of the pair stays, and letters that become neighbours later are never compared. On `abba` it returns `aba`, but the answer is empty.

<figure data-figure="compared-with-input"></figure>

### Cost

Each letter goes on the stack at most once and comes off at most once. So this is O(n) time. If nothing cancels, the stack holds every letter: O(n) space.
