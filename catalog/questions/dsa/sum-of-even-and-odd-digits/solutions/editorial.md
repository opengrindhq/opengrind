## Split digit by digit

Telling even from odd is easy for one digit. The work is in getting each digit out of `n`, once, and in knowing when to stop.

The simplest way turns `n` into text. Read each character as a digit, and add it to the even sum or the odd sum. That is one step for each digit, and `n` has at most ten. It is a good answer already. It only stores the digits a second time, as text.

Arithmetic can read the digits without the text. The last digit is `n % 10`, and dividing by 10, without the fraction, takes it off. This saves only the small piece of memory the text used. The number of steps stays the same.

So each pass does three things. It reads the last digit, adds it to the sum that fits its value, and takes it off `n`. When `n` is 0, no digit is left.

The picture below runs this on 4827. Watch `n` lose one digit in every row, while just one of the two sums takes it in.

<figure data-figure="one-by-one"></figure>

### Why it's correct

Each pass takes exactly one digit off `n`, and the loop ends only when none is left. So no digit is skipped, and none is added twice. The test `digit % 2` looks only at the digit's value, so the digit joins the right sum. The digits come out from right to left, but the order of adding never changes a sum.

A digit can be 0 while `n` is not. The loop tests what is left of `n`, never the digit, so it goes on past a zero. The next picture shows this on 50301.

<figure data-figure="zero-goes-on"></figure>

When `n` is a single digit, one pass is enough. For `n = 0`, that pass adds 0 to the even sum, and the answer is `[0, 0]`. The code tests `n` at the end of a pass. Testing `n > 0` at the start works too, because both sums already hold 0.

### The mistakes to avoid

**Stopping one digit early.** It is tempting to loop while `n > 10`, then add what is left as the last digit. That works until exactly 10 is left. The picture below runs it on 10.

<figure data-figure="ten-left"></figure>

The same thing happens to any number of two or more digits that starts with 1 and then 0, such as 1000000. Taking digits off the end always brings it down to 10.

**Going by the place of a digit.** The even digits are the ones with an even value, not the ones in even places. On 357, going by place puts two odd digits in the even sum, as the picture below shows.

<figure data-figure="value-not-place"></figure>

### Cost

Each pass divides `n` by 10, so there is one pass for each digit: O(log n) time. The largest `n`, one billion, has ten digits, so that is at most ten passes. We keep one digit and two sums, so it is O(1) space.
