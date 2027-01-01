## Check every number

Testing one number is easy: add its digits and see whether the sum is in the band. The trouble is the range, which can hold 10^22 numbers.

The direct way goes from `num1` to `num2` and tests each one. The picture below does this for 101 to 105, where the digit sum must be 2.

<figure data-figure="each-number"></figure>

It is correct, because no number is skipped. But with N numbers of up to L digits, it takes O(N · L) time. At a billion numbers a second, 10^22 of them would take over 300,000 years. It needs O(L) space, for the number being checked.

Look at 101 to 105 again. They share their first two digits, and only the last digit changes. Numbers that start alike can be counted together.

## Digit DP on each bound

### Turn the range into two counts

A range has two ends to watch. Suppose we have a function that counts the good numbers from 0 up to one bound. Then two calls and a small repair give the range.

<figure data-figure="two-counts"></figure>

The repair is easy to forget. Take `num1` and `num2` both equal to 7, with a band of 7 to 7. The two counts cancel, and we get 0. The answer is 1.

### Count the ways to fill free digits

Now build a number from its first digit. Say the bound is 121 and the first digit is 0. Whatever comes next, the number stays below 121. The last two digits are free: each can be anything from 0 to 9.

How many of those 100 numbers are good? We need the number of ways two free digits can reach each sum. Watch how each row below comes from the row above it.

<figure data-figure="free-digits"></figure>

In the code, `ways[k][s]` is the number of ways `k` free digits can add up to `s`. The first of them is some `d`, and the other `k - 1` must bring `s - d`. So `ways[k][s]` is the sum of `ways[k - 1][s - d]` over every digit `d` that is not above `s`.

### Walk along the bound

Go through the bound's digits from the left. At each place there are three cases:

- **A smaller digit** frees every digit after it. Read the count from `ways`.
- **The same digit** keeps us on the bound, so go on to the next place.
- **A larger digit** passes the bound, so it is never tried.

The picture counts up to 121 with a band of 2 to 3. Watch the two "need" columns. They are the band minus the sum so far, and they pick the cells to add.

<figure data-figure="walk"></figure>

Choosing digits from the left, and reading stored counts for the rest, is called digit DP.

### Why nothing is missed

Take any number below the bound, with zeros in front to match its length. It first differs from the bound at one place, and its digit there is smaller. So it is counted once, in the group for that place and that digit. The bound differs nowhere, so it gets a check of its own at the end.

Zeros in front are harmless, because they add nothing to a digit sum. The number 0 is in the first group too, but its sum is 0 and the band starts at 1 or more.

### Keep the counts small

There can be 10^22 good numbers, which doesn't fit in 64 bits. Take the remainder as you add. The two counts are then remainders, so their difference can be negative. In C++, Java and JavaScript, add the modulus back in that case.

### Cost

Let L be the number of digits, at most 23, and S = 9L the largest digit sum. Filling `ways` takes 10 additions for each of its L · S cells. Each walk tries at most 9 digits at each of L places, and adds up to S cells for each. So the time is O(10 · L · S), about 50,000 steps for each part. The space is O(L · S).
