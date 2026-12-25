## Fill left to right, trying the largest number first

Each number k has a simple rule: its two copies sit k positions apart. The hard part is that all the copies share one line of 2n - 1 positions. A number that fits now can block every number that comes later.

The simplest way is to build every valid sequence and keep the largest. For n = 10 there are 8,316 of them, and a recursive search makes over a million calls to find them all. Nearly all of that work goes into sequences that lose.

**The first position decides first, so try the largest number there first.** Then do the same at the next empty position. The first complete sequence we reach is the answer, so we can stop there.

A number k fits at position p when p and p + k are both empty, and p + k is not past the end. The 1 has a single copy, so it only needs p.

### Why one pass isn't enough

It is tempting to place the largest number that fits and never look back. The picture below does this for n = 6. Watch position 4.

<figure data-figure="stuck"></figure>

This greedy fill works up to n = 4, then gets stuck for every n from 5 to 20. The test `six-stuck` catches it.

### Go back when stuck

When nothing fits, take back the last number placed and try the next smaller one in its position. If none is left there either, go back one more. This is called backtracking.

The picture below runs it on the same n = 6. Watch the crossed numbers, and which choice ends up changing.

<figure data-figure="search"></figure>

In the code, `place(pos)` fills the sequence from `pos` onward. It returns true once every position is filled, and every caller then stops at once. If it returns false, the caller empties both positions, frees the number and tries the next one. Emptying only the first copy leaves a stray number behind, and `six-stuck` catches that too.

### Why it's correct

No valid sequence is missed. A number is skipped only when it doesn't fit, or when every way to go on from it has failed.

The first complete sequence is also the largest. Any other valid sequence first differs from it at some position. Every larger number there was already ruled out, so the other sequence has a smaller number at that position.

### Cost

Each level of the search picks one unused number, so there are at most about n! ways to choose. Each call tries up to n numbers. That bounds the time at O(n × n!), which would be far too slow if it were ever reached.

It isn't reached here. For n = 10 the search makes 673 calls instead of over a million. No n up to 20 needs more than 3,464. That is a measured count, not a proof for larger n.

The sequence, the used numbers and the depth of the calls take O(n) space.
