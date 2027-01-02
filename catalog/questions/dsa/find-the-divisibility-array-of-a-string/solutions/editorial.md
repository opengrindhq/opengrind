## Keep the whole number

Checking one number is easy: divide by `m` and see whether anything is left over. What is left over is the **remainder**. The hard part is the size. The word can have 100,000 digits, and so can the last prefix.

The prefixes are closely related, though. A new digit goes on the right, so every earlier digit moves one place left and is worth ten times as much. The new number is **ten times the old one, plus the digit**.

So keep the number, grow it by one digit at a time, and divide at every step. The picture below does this for `17225` with `m = 7`. Watch the orange number.

<figure data-figure="whole"></figure>

The answers are right, but the number gains a digit at almost every step. No built-in integer holds 100,000 digits, so we need a big-number type. Multiplying or dividing such a number works through all its digits. Over n steps that adds up to O(n²) time, and the number itself takes O(n) space.

## Keep a running remainder

Most of that number does no work. Take 17, which is two full sevens and 3 left over. Multiply by ten, and the two full sevens become twenty. **Full sevens stay full sevens, so they never change what is left over.**

The picture below follows that step, from 17 to 172.

<figure data-figure="sevens-stay"></figure>

The 3 and the digit 2 gave the new remainder by themselves. So keep only the remainder, starting at 0. For each digit, multiply it by 10, add the digit, and take out the full groups of `m`. In code this is `(remainder * 10 + digit) % m`.

The picture below runs this on the same word. The board has seven cells to a row, so a full row is a full seven. Compare the left over column with the first picture's: it is the same, and the sums stay small.

<figure data-figure="update"></figure>

### Why it never misses

Before each digit, the prefix is some multiple of `m` plus the remainder we hold. At the start both are 0. Multiplying by ten and adding the digit keeps this true, and so does taking out another `m`. So the prefix is a multiple of `m` exactly when the remainder is 0.

A remainder of 0 is not the end. In `17225`, the prefix 1722 is a multiple of 7, and 17225 is not. Leading zeros need no special case: the remainder stays 0, and 0 is a multiple of every `m`.

### Where near misses go wrong

One shortcut looks only at the newest digit. On `13` with `m = 3`, the test `last-digit-trap`, it sees a 3 and answers 1. But 13 leaves 1.

Another keeps the whole prefix in a 64-bit integer. The test `two-to-the-64` ends on 2⁶⁴, which wraps round to 0 and looks like a multiple of 10.

The remainder has a limit to watch too. It can be almost 10⁹, so ten times it can be almost 10¹⁰. That doesn't fit in 32 bits, so C++ and Java need a 64-bit integer for the sum. The test `ten-times-overflow` catches this.

### Cost

Each digit takes one multiplication, one addition and one division, all on numbers below 10¹⁰. The time is O(n). Beyond the answer we keep one remainder, so the extra space is O(1).
