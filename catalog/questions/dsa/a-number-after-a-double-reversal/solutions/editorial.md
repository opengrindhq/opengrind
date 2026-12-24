## Turn the number around twice and compare

Turning something around twice should bring it back. Here it sometimes doesn't, because a turn can drop a digit.

The simplest way is to do what the statement says. Turn `num` around to get `first`, turn `first` around to get `second`, and compare `second` with `num`. With at most seven digits, that is already fast enough.

The picture below does this for the first example, `4070`. It has two zeros, so watch what happens to each of them.

<figure data-figure="digit-dropped"></figure>

Only the zero at the end was dropped. The first turn put it in front, where a zero counts for nothing. The zero inside the number always had a digit that is not a zero before it, so it stayed.

The next picture does the same for `1234`. Its last digit is not a zero, so nothing is dropped.

<figure data-figure="comes-back"></figure>

A number can end in more than one zero. In `3000`, every zero after the 3 lands in front, so watch how many are dropped.

<figure data-figure="zeros-dropped"></figure>

One number ends in a zero and still comes back: 0 itself. Its zero is the whole number, so there is nothing to drop.

<figure data-figure="only-zero"></figure>

### In code

The Python solution writes the number as text and reads it backwards. Turning the text into a number again drops the zeros in front.

The other three languages take digits off the end with arithmetic. The remainder after dividing by 10 is the last digit, and dividing by 10 removes it. Each digit joins the end of the new number: multiply that number by 10, then add the digit. A zero taken first leaves the new number at 0, so it is dropped with no extra rule.

### Why it is correct

The code follows the statement step by step, so it returns what is asked. The pictures also show when the answer is `true`:

- If the last digit is not a zero, the first turn drops nothing, so `first` has every digit of `num`. The second turn drops nothing either, because it puts the first digit of `num` in front, and that is never a zero. The digits are back in order.
- If the last digit is a zero and `num` is more than 0, the first turn drops it. No later step can tell that it was there, so `second` is shorter than `num`.
- If `num` is 0, it turns into 0 both times, so it comes back.

So one line would do: return whether `num` is 0 or its last digit is not 0. Two near-misses fail on a test. Checking only the last digit gives `false` for `0`. Looking for a zero anywhere gives `false` for `1203`, which does come back.

### Cost

Each turn does a constant amount of work for each digit. The number of digits grows with the logarithm of `num`, so this is O(log num) time. The arithmetic version keeps only a few numbers, which is O(1) space. The text version also stores the digits, which is O(log num) space.
