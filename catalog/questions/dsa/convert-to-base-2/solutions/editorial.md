## Try every text in turn

In base 2, every `1` adds to the number. Here, every second place takes away. So we can't start with the largest place that fits and work down, as we might in base 2.

The simplest way is to guess. Go through the texts 0, 1, 10, 11, 100 and so on, in counting order. Add up the places marked `1` in each, and stop when they add up to `n`.

The picture below looks for 2. Watch the last column: the values don't rise one by one.

<figure data-figure="every-text"></figure>

Two texts add up to more than 2 before the right one comes. So passing `n` is no reason to stop.

This is correct, because every whole number has a text and we skip none. But it is slow. For 1,000,000,000 it goes through about 1.3 billion texts.

### Cost

The number of texts grows in step with `n`: it is never more than about `5n`. Each text has O(log n) digits to add up. That is O(n log n) time, and O(log n) space for one text. We want one step per digit instead.

## Find the last digit first

Look at what the places are worth: 1, -2, 4, -8, 16. **Every place but the last is worth an even amount.** So the last digit must be 1 when `n` is odd, and 0 when `n` is even. There is no choice to make.

Subtract that digit, and the other places must add up to what is left. How do we find their digits? The next picture shows 6, then divides everything by -2.

<figure data-figure="last-digit"></figure>

Each worth becomes the worth of the place on its right. So the digits we still need are the digits of a new number, and we find its last digit the same way.

The picture below runs this on 6. Watch the orange cells: the result of one line is the number on the next.

<figure data-figure="peel-digits"></figure>

The number can go below zero on the way. That is fine, because -3 is odd just as 3 is. The code reads the digit with `n & 1`, which is 1 for every odd number, negative ones too.

### Why it is correct

Each digit is forced, so no other text could work. After the digit is subtracted, the number is even, so dividing by -2 leaves no fraction.

Each step about halves the size of the number, ignoring its sign. It must come down to 1 or -1. From -1 the next number is 1, and from 1 it is 0, where the loop stops. So the last digit found is always 1, and the answer never starts with a 0.

### Subtract before you divide

It is tempting to divide `n` itself and drop the fraction. The next picture tries that on 6.

<figure data-figure="digit-left-in"></figure>

The digit 1 has been written, but it is still inside -3 when we divide. Subtract it first and nothing is ever rounded.

The `%` operator has its own trap. In Python, `-3 % -2` is -1, and in C++, Java and JavaScript `-3 % 2` is -1 as well. A digit of -1 is not allowed.

### Order and zero

The last digit comes out first. For 6 the digits come out as 0, 1, 0, 1, 1. Turn them around to get `11010`.

Zero needs its own line. The loop never runs for it, so the text would be empty. Return `"0"` before starting.

### Cost

There is one step for each digit, and the number of digits grows with log n. That is O(log n) time, and O(log n) space for the digits. For 1,000,000,000 it takes 31 steps, not 1.3 billion texts.
