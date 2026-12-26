## Search over the pairs still tied, one more position each round

A position that looks useful on its own may add nothing once others are chosen. So we can't judge one position at a time.

The simplest way is to test every set of positions, smallest first, and stop at the first that works. With 100 positions there are about 3.9 million sets of four. There are 75 million sets of five.

### What a position does

Call two strings tied when they agree at every position checked. The picture below compares each pair in the first example. Watch the rows of the lower grid fill in.

<figure data-figure="pairs-apart"></figure>

So a set of positions works when no pair is left tied.

### Keeping every position that helps

A quick idea is to go left to right and keep each position that tells a tied pair apart. The picture below runs it on `first-fit-trap`.

<figure data-figure="keep-helpful"></figure>

It returns 3, but 2 are enough. No single choice is safe, so we must try them all.

### Same ties, same future

We don't need every set of positions, though. **If two sets leave the same pairs tied, whatever finishes one finishes the other.** So we remember only the ties, not the positions that led to them.

Start with every pair tied. In each round, check one more position from every result of the round before. The picture below does this on the first example. Position 1 is the same in all three strings, so it is dropped before the search.

<figure data-figure="one-more"></figure>

Here nothing repeats yet. The next picture has four strings, and different positions start to meet at the same ties. Watch for the grey columns.

<figure data-figure="rounds"></figure>

This is breadth-first search, a search that finishes everything one step away before going two steps away. Here a step is one more position.

### Why the first finish is the fewest

Round `r` covers every choice of `r` positions. A result is skipped only if the same ties were reached with no more positions, so nothing is lost. If fewer positions could work, an earlier round would have ended with no ties.

The last picture also breaks a tempting shortcut. Two positions give four codes, so four strings seem to need only two. But each position there tells just one string apart, and the answer to `log-trap` is 3.

### Pairs as bits

Give each pair one bit of a number, a bitmask. A position's mask `m` has the bits of the pairs it tells apart. If `s` holds the ties, `s & ~m` holds the ones left.

Ten strings make 45 pairs, so a 32-bit number is too small. A version that wraps at 32 bits returns 3 on `ten-five`, where the answer is 4.

### Cost

Strings tied together form a group, so a set of ties is a way to split the strings into groups. Ten strings can be split in 115,975 ways, however many positions there are.

Call the number of results reached `B`. Each one tries up to `k` positions, so the search takes O(B × k) time, at most about 11.6 million tries. Building the masks for `n` strings adds O(n² × k). The results remembered take O(B) space.
