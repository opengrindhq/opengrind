## Write the original string out first

Walking along a string is easy. The hard part is that this one may be far too long to write down.

The simplest way ignores that. The constructor reads each letter with its count and writes out that many copies. The copies join into the original string, called `text`. Then `next` reads along `text`, and `has_next` checks whether the reading position is still inside it.

The picture below does this for the second example, `q1r2q1`. Watch how much is written before anyone asks for a letter.

<figure data-figure="expand-all"></figure>

It is correct, and each call is O(1). But building takes O(L) time and space, where `L` is the length of the original string. One count can be a billion. A compressed string of 1000 characters can stand for about 100 billion letters.

## Count down the copies of each letter

The copies of a letter are all the same, so we don't need to write them out. We only need to know how many are left.

Call a letter with its count a **run**. The constructor reads the string once and stores each run as its letter and its copies left. This way of storing repeats is called run-length encoding.

A count can have several digits, so we keep reading until the next letter or the end of the string. The picture below reads `a10b1`.

<figure data-figure="read-count"></figure>

Taking only one digit looks fine on the examples, because their counts are all below 10. The picture below runs that version on the same string.

<figure data-figure="one-digit-trap"></figure>

Now each call works on one run, the current one. `next` makes its copies left one smaller and returns its letter. When a run has 0 left, it is used up.

Both methods start with the same small loop: while the current run is used up, pass it. Then `has_next` checks whether any run is left. If none is, `next` returns a space.

The picture below runs this on the first example, `m3k1`. Watch the call after the last `m`.

<figure data-figure="count-down"></figure>

### Why it is correct

Runs are stored in the order of the string, and each gives exactly as many copies as its count. A run is passed only at 0 left, so no letter is missed. After the loop, a current run always has a copy to give. So having a current run is all `has_next` needs to check.

Two runs of the same letter, as in `a2a1`, need no special case. The second run follows the first and gives the same letter.

### Why has_next needs the loop too

After the last copy is taken, the used-up run is still current. A `has_next` that skips the loop finds a run and says true. The picture below shows it on `x2`.

<figure data-figure="has-next-trap"></figure>

### Cost

Reading a string of `n` characters takes O(n) time. The runs take O(n) space, whatever the counts are.

After that, each call is O(1). Every count is at least 1, so a call passes at most one used-up run.
