## Count, multiply, then divide

Counting the letter is the easy part. The care goes into the sums after it: in the wrong order, they throw the answer away.

Start with what the answer means. It is the largest whole percent that does not go past the matches. In `mississippi`, the letter `s` matches 4 of the 11 characters. Taking 4 out of 11 as a percentage gives 36 and a fraction.

A first try might test the whole percents one by one, from 1 upwards, and stop when one is too large. That is correct. It takes up to 101 tests on top of the count. The picture below shows the last three.

<figure data-figure="whole-percents"></figure>

The last step shows the shortcut. The answer is how many whole 11s fit in 400, and a single division tells us that. This saves the 101 tests, though not much time, because reading the string was already needed.

So the work is one count and two sums:

1. Count the characters that equal the letter.
2. Multiply the count by 100.
3. Divide by the length and keep only the whole part. This is called integer division.

Watch the two boxes on the right. They wait until the whole string is read.

<figure data-figure="walk"></figure>

### Why it's correct

Every character is compared once, so the count is exact. Multiplying it by 100 is exact too. Only the last step drops anything, and what it drops is less than one percent. That is the rounding down the question asks for.

If the letter never appears, the count is 0 and so is the answer. The string is never empty, so we never divide by 0.

### The traps

**Dividing first.** Integer division drops the fraction, and here the fraction is the whole share. The picture below runs that order on `banana`, where half the characters match.

<figure data-figure="divide-first"></figure>

**Keeping the share as a decimal.** This looks safe, because no fraction is dropped early. But many decimals can't be stored exactly. With 29 matches in 50 characters, the tiny error costs a whole percent.

<figure data-figure="decimals"></figure>

Multiplying first avoids both traps. JavaScript has no integer division for ordinary numbers, so its code divides and then calls `Math.floor`. That is safe here, because both numbers are small whole numbers when they are divided.

**Rounding to the nearest percent.** In `aab`, the letter `a` is 2 of 3 characters, which is 66 and two thirds. The answer is 66, not 67.

### Cost

We read each character once, so for a string of n characters the time is O(n). The two sums take the same time for any string. We keep three numbers, so the extra space is O(1).
