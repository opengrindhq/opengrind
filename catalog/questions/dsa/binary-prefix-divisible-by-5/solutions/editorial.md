## Rebuild each prefix as a number

Checking one number is easy: divide by 5 and see whether anything is left over. The hard part is the size. The array can hold 100,000 bits, and so can the last prefix.

The direct way takes each position in turn. Read every bit from the front up to it, work out the value they spell, and divide by 5. What is left over is the **remainder**. The prefix is divisible by 5 when the remainder is 0.

The picture below does this for `1, 1, 0, 0, 1`. Watch the orange bits, which an earlier step had already read.

<figure data-figure="rebuild"></figure>

This is correct, but it reads the first bit n times for an array of n bits, the second n − 1 times, and so on. That adds up to about n²/2 reads, so the time is O(n²). For 100,000 bits that is 5 billion. The longest value also needs O(n) space.

## One small update per bit

We need a way to use the last step's work. A new bit goes on the right, so every earlier bit moves one place left and is worth twice as much. The new value is **the old value doubled, plus the bit**.

That saves the reading, but the value would still grow to 100,000 bits. So look at what doubling does to the fives. Take 6, which is one five and 1 left over. Doubled, it is two fives and 2 left over. **Fives stay fives, so they never change the next remainder.**

So keep only the remainder, starting at 0. For each bit, double it and add the bit. If the total holds a full five, take that five out. In code this is `(remainder * 2 + bit) % 5`.

The picture below runs this on the same array. The board has five cells to a row, so a full row is a five. Compare the remainders with the first picture's: they are the same, and no value was built.

<figure data-figure="update"></figure>

### Why it never misses

Before each bit, the prefix is some fives plus the remainder we hold. That is true at the start, where both are 0. Doubling and adding the bit keeps it true, and taking out a five only moves it to the fives. So a remainder of 0 means the prefix is all fives, and any other remainder means it isn't.

A remainder of 0 is not the end. In `1, 0, 1, 0, 1` the prefix 5 is divisible, 10 is too, and then 21 is not. Leading zeros need no special case: 0 doubled is 0, and 0 is divisible by 5.

### Where near misses go wrong

One shortcut answers true whenever the newest bit is 0. The picture below runs it on `1, 0, 1, 0, 1`, the test `lone-bits`.

<figure data-figure="newest-bit"></figure>

Another keeps the whole value in a 32-bit integer. It works until a prefix has 33 bits, and then the top bit is dropped. The test `thirty-three-bits` ends with 2³² + 4, which is divisible by 5. Without its top bit only 4 is left, and the answer comes out false.

### Cost

Each bit takes one doubling, one addition and one division, all on numbers below 10. The time is O(n). Beyond the answer we keep one remainder, so the extra space is O(1).
