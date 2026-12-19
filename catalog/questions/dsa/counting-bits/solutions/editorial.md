## Count the bits of each number

Every number needs its own count, and a count seems to need the whole number read, bit by bit. Read that way, the work grows with every number and every bit.

The direct way does exactly that. Take a number and look at its last bit with `x & 1`: add one if it is a 1. Then shift the number right one place with `x >>= 1`, so the last bit falls off. Repeat until nothing is left.

The picture below runs this on the second example, `n = 6`. Each row is one number in binary. Each step counts one row and puts its count in the next box of `ans`.

<figure data-figure="count-each"></figure>

This is correct, because every 1 bit falls off the end once and is added. But each number starts from scratch. Row 6 is `110`, and its first two bits are row 3, `11`, read again.

A number up to 100,000 has at most 17 bits. So this is O(n log n) time, and O(1) space besides the answer. That is fast enough here, but the task asks for linear time.

## Reuse the count for the number with its last bit removed

Shifting a number right drops only its last bit, and leaves a smaller number whose count we already have.

Take 6, which is `110`. Shift it right one place and you get `11`, which is 3. Every bit of 6 except the last is still there. So 6 has as many ones as 3, plus its last bit.

In code, the smaller number is `half = i >> 1` and the last bit is `low = i & 1`. Then `ans[i] = ans[half] + low`.

The picture below fills `ans` for the same example. In each step, watch the blue bits of row `i`. They reappear one place to the right in row `half`. The purple last bit is what falls off, and the arrow adds it to box `half`.

<figure data-figure="drop-last-bit"></figure>

### Why it is right

The shift keeps every bit but the last, in the same order, and adds a zero at the front. A zero adds no ones. So the count of `half` is exactly the ones that `i` keeps, and `low` is the one it might lose.

The order is safe too. For any `i` of 1 or more, `half` is smaller than `i`. Filling the boxes from 0 upward means box `half` is always filled before anything reads it. Box 0 starts at 0, since zero has no ones.

Each answer is built from a smaller answer that is stored. That is dynamic programming over the numbers 0 to `n`.

### The trap

A tempting shortcut copies the box before and adds one when the number is odd. It goes wrong the first time counting up turns several ones into zeros. Going from 3 to 4, `011` becomes `100`: two ones turn to zeros and one new one appears, so the count drops by one. The picture below shows the shortcut filling the same boxes.

<figure data-figure="odd-shortcut"></figure>

On the test `four`, it says 4 has two ones, but it has one. Every box after the first wrong one copies the mistake.

A second slip is adding the last bit of `half` instead of the last bit of `i`. The bit that fell off belongs to `i`.

### Cost

Each number takes one shift, one `&` and one lookup, so this is O(n) time. The only space is the answer itself, O(n), and O(1) besides it.
