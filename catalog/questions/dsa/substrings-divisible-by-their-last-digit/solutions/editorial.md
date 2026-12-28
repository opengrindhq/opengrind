## Test every substring

The number we divide by changes with every substring, because it is the substring's own last digit. So there is no single rule to apply to the whole string.

The simplest way is to test them all. Fix the last digit, `d`. Then grow the substring to the left, one digit at a time. Each new digit adds itself times 10, 100 and so on. We keep only the remainder by `d`, so the number never gets long.

The picture below runs this on `10427968`. Each step fills the column of one last digit. A 0 means the substring counts.

<figure data-figure="every-substring"></figure>

It is correct, because no substring is skipped. But 100,000 digits make about 5 billion substrings. That is O(n²) time, which is too slow. The remainders of one column take O(n) space.

Look at the columns, though. The ones for 1, 2 and 4 are all zeros. The one for 8 is the same from the third digit up. We need a way to settle a whole column at once.

## Count the starts that work for each last digit

In one column, the last digit never changes. So neither does the number we divide by, and there are only nine to think about.

### The last few digits settle 1, 2, 4, 5 and 8

Any value is some tens plus its last digit. Ten is a multiple of 1, 2 and 5, so those always count.

A hundred is a multiple of 4, so only the last two digits matter there. A thousand is a multiple of 8, so there it is the last three. The picture below settles these columns.

<figure data-figure="last-digits"></figure>

Two digits are not enough for 8. In `1108` the last two make 8, but 108 leaves 4. Checking only two returns 7 there, and the answer is 5.

### Digit sums settle 3, 6 and 9

10 leaves 1 when divided by 3 or 9, and so do 100 and 1000. So a number leaves the same remainder as the sum of its digits.

A prefix is the front of the string, up to some digit. A substring's digit sum is one prefix's sum minus an earlier one's. If both leave the same remainder, the remainders cancel, and the substring's sum is a multiple.

So we keep a counter for each remainder. At a 9, the counter for the current remainder says how many starts work. A 3 does the same by 3. A 6 is already even, so it also needs only the check by 3. Watch the 9 and the 6 in the picture below.

<figure data-figure="digit-sums"></figure>

The empty prefix, before the first digit, leaves 0 and must be counted too. Without it, `7` returns 0 where the answer is 1.

### Weights settle 7

10 leaves 3 when divided by 7, so digit sums fail here. A digit's worth changes each time another digit follows it.

But 5 × 10 = 50, which leaves 1. So a 5 undoes a 10. Give the first digit the weight 1, the next 5, the next 25, and add up digit × weight.

Take the `427` in our string. Its weights are 4, 6 and 2, once we keep only remainders by 7. The sum is 16 + 12 + 14 = 42, a multiple of 7, and 427 is 7 × 61. A substring's weighted sum leaves the same remainder as its value times some fives. Multiplying by 5 never makes or breaks a multiple of 7. So the two are multiples of 7 together.

Now equal remainders cancel, as before.

<figure data-figure="weighted-sums"></figure>

### Why nothing is missed

Every substring has one last digit, and it is judged once, when we reach it. By then every earlier prefix is in the counters. We read a counter before raising it, so the empty substring never counts.

### Cost

Each digit costs a few sums, at most one counter read and three updates. That is O(n) time. The 3 + 9 + 7 counters never grow, so it is O(1) space.

The answer can pass 5 billion, so C++ and Java need a 64-bit total.
