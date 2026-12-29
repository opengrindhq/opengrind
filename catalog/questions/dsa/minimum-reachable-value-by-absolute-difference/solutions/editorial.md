## Follow the operation until it goes back and forth

The operation can be applied forever, and the values don't always fall. So the hard part is knowing when to stop.

Look at the operation on two rows of cells, one for A and one for B. The difference is the cells that one row has and the other lacks. While A is the longer row, that is A with one B taken off, so A falls. Once A is shorter than B, it is what A lacks to reach B.

The picture below runs this on 11 and 4. Watch what happens after A drops below 4.

<figure data-figure="walk"></figure>

A goes to 3, then 1, then back to 3. The next value depends only on A, because B never changes. So once A returns to an earlier value, it can only repeat. We keep the smallest value seen and stop there.

### When B is zero or negative

Zero changes nothing: `|A - 0|` is A. A negative B makes A grow, as the picture below shows for 5 and -3.

<figure data-figure="negative-b"></figure>

In both cases the smallest value is the starting A. Without this check, a negative B would keep the loop running forever.

### Cost

Each operation takes one B off A, so there are about A / B of them. That is O(A / B) time and O(1) space. With A at 1,000,000,000 and B at 1, it takes a billion operations, which is too slow.

## Remainder and its partner

The walk takes off the same B again and again, and every value it passes is larger than the one where the falling ends. We can skip straight to that end.

Taking B off as often as it fits leaves the remainder of A divided by B, written `A % B`. Call it `r`. The picture below finds it for 11 and 4, then lays it over B.

<figure data-figure="two-values"></figure>

So the answer is the smaller of `r` and `B - r`.

### Why nothing smaller exists

Before A drops below B, every value is at least B, and `r` is less than B. From `r` the operation gives `B - r`, and from `B - r` it gives `r` again. So those two are the only values left to compare. If A starts below B, the remainder is A itself, so the same line works.

If B divides A exactly, `r` is 0. The answer is 0, and `B - r` is B, which loses the comparison.

### Two slips to avoid

Returning `r` alone stops one operation too early. For 9 and 10, `r` is 9, but one operation gives 1.

Returning the greatest common divisor, the largest number that divides both, is also wrong. Finding it takes remainders in turn, so both numbers shrink. Here B stays fixed. For 3 and 10 the greatest common divisor is 1, but A only goes 3, 7, 3, 7. The answer is 3.

### Cost

One remainder, one subtraction and one comparison: O(1) time and O(1) space. The check for a zero or negative B still comes first, because dividing by zero is an error.
