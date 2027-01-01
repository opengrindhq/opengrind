## Multiply by ten and divide again

The answer can have 10,000 digits after the point. A floating point number holds about 16. So we must make the digits ourselves, with integers.

Integer division gives the part before the point: 7 fits into 22 three times. How do we reach the digits behind it? Make the number ten times larger. 220 divided by 7 is 31, so one more digit, the 1, has moved in front of the point.

Repeat that `n` times, and keep the last digit of each result. The picture below does it for 22 ÷ 7 with five digits. Watch the first column.

<figure data-figure="grow"></figure>

It is correct, and it cuts without rounding, because integer division drops the rest. But the number gains a digit on every pass. It soon outgrows a 64-bit integer, so it needs a big integer. By the end it is about 10,000 digits long, and each pass works through all of it. That is O(n²) time and O(n) space.

Each pass also repeats old work. Only the last digit is new.

## Remainder digit by digit

After a digit is written, only the leftover matters for the digits still to come. 7 fits into 22 three times and uses up 21. The 3 is on the page, so those 21 are done with. What remains to be divided is 1.

So keep the 1 and forget the 22. In the next place down, 1 is worth 10. 7 fits into 10 once, which is the next digit, and 3 are left over. Then 3 becomes 30, and so on. This is long division, as done on paper.

The picture below walks the same example. In each column, a leftover becomes ten times as many, and the nine boxes show how many 7s fit. What doesn't fit, in orange, starts the next column.

<figure data-figure="leftover"></figure>

The numbers stay small here. A leftover is always below `y`, so ten times it is below a billion.

### Why the digits are right

A leftover is smaller than `y`, so ten times the leftover is smaller than ten `y`s. At most nine fit, so each pass gives exactly one digit. Nothing is lost between passes, because all that wasn't used is carried on. Stopping after `n` passes is the cut: the last leftover is simply dropped.

Run exactly `n` passes, even when nothing is left over. Each further pass then writes a 0. Stopping early on 22 ÷ 8 returns `2.75`, but the test `exact-finish` wants `2.75000`.

### The sign

Divide without signs, and add the sign at the end. The answer is negative when exactly one of `x` and `y` is. There is one exception: -1 ÷ 100 with one digit is cut to `0.0`. All its digits are zero, so it takes no minus sign. That can only be known once the digits are written.

### Cost

There are `n` passes, and each does a few sums on small numbers. That is O(n) time. The string of digits takes O(n) space.
