## Try each first piece, then follow the forced chain

There are many places to cut. Between two neighbouring digits we can cut or not. Twenty digits have 19 such gaps, so there are 2^19 = 524,288 ways to choose, and all but the uncut string count.

We could build every cut and check its values. That is O(2^n × n) time, and one more digit doubles the work. Most of it repeats the same failure.

Look at `7778`, the third example. If the first piece is 7, the next must be 6. The digits after the cut start with 7, so this start has failed. How we cut the rest no longer matters.

The picture below shows all seven ways to cut those four digits. Watch how many rows each step turns red.

<figure data-figure="every-cut"></figure>

**The first piece decides everything after it.** Its value fixes the next value, one less. That value fixes which digits must come next, and how many. So the only real choice is the length of the first piece, and `n` digits leave at most `n - 1` lengths.

For each length, follow the chain:

1. Work out the value the next piece must have.
2. Skip any leading zeros, since they don't change a value.
3. Check that the next digits spell that value. If they do, cut after them. If not, this first piece fails.

If the digits run out right after a match, the answer is `true`.

The picture below runs this on `11100908`. Watch the green digits: each group is spelled by a value we never chose.

<figure data-figure="forced-chain"></figure>

Trying a choice, and giving it up for the next one when it fails, is called backtracking. Here only the first cut is a choice.

### Why no cut is missed

Take a piece that must be worth 9. It can start with zeros, and then it must have the digit 9 and stop. Ending sooner leaves only zeros, and ending later makes the value too large. So there is one place to cut.

Zero is the special case. No piece can be worth less than 0, so a 0 piece must be the last one. When the needed value is 0, every digit left must be a zero. That is how `1000` passes, as 1 and 000. A first piece worth 0 fails at once, for the same reason.

### The trap: leading zeros

It is easy to look for the needed value right after the cut. The picture below shows that mistake on `3002`. The first step has the answer in hand and throws it away.

<figure data-figure="zeros-trap"></figure>

### Very long pieces

Twenty digits can overflow a 64-bit integer. We don't need values that long. A first piece worth 16 digits or more needs a next piece of at least 15 digits. Together that is 31, and the string has at most 20. So the C++, Java and JavaScript code skips such a first piece. Python's integers have no limit.

### Cost

There are at most `n - 1` first pieces. Reading one and following its chain passes over the string from left to right, which is O(n) work. That makes O(n²) time. The text of the needed value takes O(n) space.
