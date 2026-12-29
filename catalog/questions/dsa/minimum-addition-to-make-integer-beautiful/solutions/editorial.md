## Try each addition in turn

Checking one number is easy: add up its digits. The hard part is knowing how far to go. The answer can be 0, or hundreds of billions.

The simplest way is to count up. Try `x = 0`, then 1, then 2, and stop at the first `n + x` whose digits add up to `target` or less. No `x` is skipped, so the first one that works is the smallest.

The picture below runs this on `n = 4095` with `target = 12`. Watch the columns.

<figure data-figure="climb"></figure>

Most steps make things worse. Adding one makes the last digit bigger, so the sum climbs. It only falls when a 9 turns back into 0 and carries into the next place.

That makes this O(x log n) time, where `x` is the answer, because each step adds up the digits once. The space is O(1), since a number here has at most 13 digits. For `n = 123456789012` and `target = 3`, the answer is over 76 billion, which is far too many steps.

## Round up to a power of ten

Only a carry brings the sum down, and what a carry leaves behind is a zero. So the numbers worth checking are the round ones: `n` itself, then `n` rounded up to a multiple of 10, then 100, then 1000. This is a greedy approach: take the first one that fits.

**Every number we jump over has a sum at least as big as the one we just rejected.** So none of them could have fitted.

The picture below runs this on `n = 288` with `target = 8`. The columns show every number up to the answer. Watch how few of them are checked, and compare the digits of 290 with those of the numbers crossed out after it.

<figure data-figure="jumps"></figure>

Three checks do the work of thirteen.

### Why nothing is missed

Take the jump from 290 to 300. Every number skipped still starts with 2. Its tens digit is 9, and its ones digit is more than 0. Place by place, no digit is smaller than 290's, so no sum is smaller than 11.

The same holds for any jump. Say the number just rejected is a multiple of `p` (1, 10, 100 and so on), and the next step rounds up to a multiple of `10 * p`. Until that next multiple, the digits to the left can't change. The digit at place `p` can only grow, and the places to its right were already 0.

Sometimes a jump goes nowhere. 4100 is already a multiple of 100, so rounding to 100 gives 4100 again, and the next power is tried.

The loop always ends. Rounding far enough gives a 1 followed by zeros, whose digit sum is 1, and `target` is at least 1.

### Two easy mistakes

Start with `p = 1`, not 10. Rounding to a multiple of 1 gives `n` itself, so a number that is already beautiful gets the answer 0. A version that always moves to the next multiple returns 3 for `n = 7`, `target = 7`.

Don't stop at the first digit of `n`. For `n = 3999` and `target = 3`, rounding to 1000 gives 4000, whose sum is 4. The answer needs one more power: 10000.

### Cost

Each pass moves one place to the left, so there are about as many passes as digits. Each pass adds up those digits once. That is O(log² n) time: at most 13 passes over 13 digits. The space is O(1). The numbers go past 32 bits, so use a 64-bit integer.
