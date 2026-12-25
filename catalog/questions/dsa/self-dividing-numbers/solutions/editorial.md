## Check each number

We need the numbers that all of their own digits divide. No short formula lists them. But whether a number belongs depends only on that number, and the range holds at most 10,000. So we test each one directly. This is called brute force, and here it is fast enough.

That leaves one job: test a single number `n`. Its last digit is the remainder when we divide by 10. Dividing by 10 and dropping the remainder removes that digit, so the next one becomes the last.

Removing digits destroys the number, and we still need it whole for the divisions. So the digits come off a copy, `m`.

Most numbers fail, and one bad digit is enough, so we stop at the first. A digit is bad in two ways: it is zero, or it leaves a remainder. The zero must be checked first, because dividing by it is an error in most languages.

The picture below runs the fourth example, from 128 to 131. Watch `m` shrink while every division still uses the whole number. Each number ends in a different way.

<figure data-figure="verdicts"></figure>

Only 128 passes on every digit, so the answer is `[128]`. The other three numbers left five of their digits untested.

### Why it's correct

The loop visits every number from `left` to `right`, both included. A number is kept only when no digit was zero and no digit left a remainder. That is the definition, word for word. The numbers are visited in increasing order, so the result is in order too.

### The mistakes to avoid

**Testing only the last digit.** In the picture, 131 passed on its last digit and failed on the next. The picture below runs that mistake from 21 to 24. It returns 21, which is wrong.

<figure data-figure="last-digit-only"></figure>

**Skipping a zero.** It can feel harmless to ignore a zero and test the other digits. From 30 to 32, that keeps 30, because 3 divides 30. The right answer is an empty list.

**Stopping before `right`.** The right end belongs to the range. With `left` and `right` both 128, a loop that stops early returns nothing.

### Cost

Let `R` be how many numbers the range holds, and `d` the most digits any of them has. Each number takes at most `d` tests, so the time is O(R × d). Here `d` is at most 5, so the largest range needs fewer than 50,000 tests.

Besides the list it builds, the code keeps a few integers, which is O(1) space. The Java version sets aside room for the whole range first, because a Java array can't grow.
