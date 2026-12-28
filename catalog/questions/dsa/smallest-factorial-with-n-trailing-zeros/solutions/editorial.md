## Count up one number at a time

The factorials here are far too big to write down. For the largest `n`, the answer is a factorial with billions of digits. So we need the number of zeros without the number itself.

Each zero at the end is one factor of 10, and 10 is 2 × 5. Every second number gives a 2, but only every fifth gives a 5. The 2s never run out first, so **each 5 inside the numbers from 1 to `m` makes one zero of `m!`**.

Now climb from `m = 1`. At each number, divide by 5 for as long as it goes evenly, and add one zero each time. Stop as soon as there are `n` zeros.

The picture below does this for `n = 7`. Each step finds one 5 and fills one box. Watch 25: it is 5 × 5, so it takes two steps and gives two zeros.

<figure data-figure="climb"></figure>

This is correct, because every number is checked in order. The first one to reach `n` zeros is the smallest.

The climb is O(n) time, since the answer is never more than about `5n`. It is O(1) space. But for `n` = 100,000,000 it passes 400 million numbers, which is too slow.

## Binary search on the answer

Two things let us skip most of that climb.

**One guess can be counted without climbing to it.** Every fifth number holds a first 5, so up to `m` there are `m // 5` of them. Every 25th holds a second 5, so there are `m // 25` more. Then comes `m // 125`, and so on until the power passes `m`. For 28 that is 5 + 1 = 6 zeros.

**The count never goes down.** `(m + 1)!` holds every 5 that `m!` holds. So if a guess has too few zeros, every smaller number has too few as well. If it has enough, every larger number is enough too, and none of those can be the smallest.

So guess the middle number. Each count rules out one whole side. This is binary search, run on the answer instead of on a list.

We need a range that surely holds the answer. There are `n + 1` multiples of 5 up to `5n + 5`, so that number is always enough.

The picture below runs it for `n = 7`. The blue boxes are the 5s counted for each guess. The last column shows the zeros after each row, and it only grows. Green is the smallest number known to be enough.

<figure data-figure="halving"></figure>

Five counts settle all 40 numbers.

### Why it lands on the smallest

Everything crossed out on the left has too few zeros. The number at `hi` always has enough. When the two ends meet, one number is left: it has enough, and the one before it doesn't.

That is why an enough guess sets `hi = mid` and not `mid - 1`. The guess itself may be the answer.

Compare with `>=`, never `==`. The count can jump: 24! ends in 4 zeros and 25! in 6. For `n = 5` no factorial has exactly five zeros, and the answer is 25.

### The trap: a second 5

It is easy to count `m // 5` and stop there. The picture below runs that code for `n = 6`, where the answer is 25. Watch what happens to 25 at the second step.

<figure data-figure="missed-five"></figure>

From 25 on the count is too low, so the code returns 30. Adding `m // 25` alone isn't enough either. For `n = 31` the answer is 125, which holds three 5s. The loop over the powers has no such limit.

### Cost

The range holds about `5n` numbers and halves each time, which is O(log n) guesses. Each guess divides by 5, 25, 125 and so on, which is O(log n) more. Together that is O(log² n) time. For the largest `n` it is 29 guesses of at most 12 divisions each.

Only a few numbers are kept, so it is O(1) space.
