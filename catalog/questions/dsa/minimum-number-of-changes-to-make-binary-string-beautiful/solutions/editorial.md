## Read the string once

A beautiful string can be cut in many ways, and you aren't told which cut to aim for. It looks as if you must choose the cut first and the flips second.

The brute force does just that. It tries every way to cut `s` into even pieces. In each piece it flips whichever digit appears less often. A string of 8 characters has 8 ways to cut it. Two more characters double that, because the new gap can be cut or left alone. At 100,000 characters there is no hope of finishing.

But look at what all those ways have in common. The picture below lists the 8 ways to cut 8 characters. Boxes with the same number and colour are in the same piece. Read down the columns for positions 0 and 1.

<figure data-figure="cuts"></figure>

Positions 0 and 1 always share a piece, and so do 2 and 3. Every piece has an even length, so an even number of characters stands before every cut. A cut can fall before position 2 or 4, never before 1 or 3. So the two characters of such a pair must end up equal, whichever cut you choose.

That is also all we need. If every pair is equal, cut the string into pieces of length 2 and it is beautiful. So the cut no longer matters. We only have to make each pair equal, at one flip for each pair that differs.

The next picture runs this on `11011000`. Its two middle pairs differ and the other two are equal. Watch the lower row, which grows into a beautiful string.

<figure data-figure="pairs"></figure>

In code, `i` moves two positions at a time and `changes` counts the pairs that differ. The length is even, so `i + 1` is always inside the string.

### Why it is right

A pair that differs needs at least one flip, because no cut can part it. One flip is enough. No two pairs share a character, so one flip can't fix two of them. The count is therefore both reachable and the least possible.

### Two near misses

**Making the whole string one digit** flips too much. It is easy to forget that each piece picks its own digit. On `1100` it pays 2, and the answer is 0.

<figure data-figure="one-digit"></figure>

**Starting the pairs at position 1** compares characters that a cut may part, and skips both ends. On `01100110` it returns 0, and the answer is 4.

<figure data-figure="shifted"></figure>

Comparing every character with the next one mixes in those same pairs. On `0101` it counts 3, and the answer is 2.

### Cost

The loop reads each character once, so `n` characters take O(n) time. It keeps one count and one position, so the space is O(1). No method can skip a character, since flipping it could change the answer.

This is a greedy pass: each pair is settled on its own and never looked at again.
