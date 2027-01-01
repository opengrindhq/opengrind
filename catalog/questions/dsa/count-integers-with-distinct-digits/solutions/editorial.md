## Check every number

Checking one number is easy: write it out and see whether a digit appears twice. The trouble is how many numbers there are.

The picture below checks the first example, `n = 12`, one number at a time. Only 11 is crossed out.

<figure data-figure="every-number"></figure>

It is correct, because it looks at every number. But `n` can be 2 billion, and each number has up to ten digits to compare. That is O(n log n) time, since a number up to `n` has about log n digits. It is far too slow. The space is O(log n), for the digits of one number.

## Count by digit place

We don't need to see the numbers, only how many there are. So we count them in large groups, each with one product. We'll use the fourth example, `n = 2408`.

### Numbers shorter than n

Every number with fewer digits than `n` is smaller than `n`. So only the repeat rule matters.

The first digit can be 1 to 9. The second can be 0, but it can't repeat the first, so it has 9 choices too. The third has 8, and each later place has one fewer. The picture below multiplies these choices, one length at a time.

<figure data-figure="shorter"></figure>

### Numbers as long as n

Now a number can have four digits and still be too big. Compare it with `n` from the left. The first place where they differ decides everything, as the picture below shows.

<figure data-figure="decided"></figure>

Put a smaller digit there, and the number is below `n` whatever follows. So the places after it can hold any unused digits. We count them with a product, as we did for the shorter numbers.

So we walk along `n`. At each place we count the unused digits smaller than `n`'s digit. At the first place, 0 is left out. Each of those choices leads to the same number of ways to fill the rest. Then we keep `n`'s own digit, mark it used, and move on.

The picture below does this for 2408. Watch the crosses: at the last place, 0, 2 and 4 are smaller than 8 but already used.

<figure data-figure="along-n"></figure>

When the walk reaches the end, no digit of `n` repeated. So `n` itself is distinct, and we add 1.

Sometimes `n` repeats a digit on the way. Then every number that still matches `n` has that repeat too, so the walk stops. The picture below shows it for `n = 1000`.

<figure data-figure="stop-at-repeat"></figure>

The order matters here. We count the smaller digits first, and only then ask whether `n`'s own digit is a repeat. On `n = 1111`, stopping first would miss the 56 numbers that start with 10.

### Why nothing is missed or counted twice

Take any distinct number below `n`. Either it is shorter than `n`, or there is exactly one first place where it has a smaller digit. So it falls in exactly one group. Only `n` itself is left, and it is checked at the end.

This is a small case of digit dynamic programming, or digit DP: building numbers place by place against a limit. Here a product replaces the usual table, because the ways to fill the rest depend only on how many digits are unused and how many places are left.

### Cost

The work depends on how many digits `n` has, not on `n`. Each place looks at no more than ten digits and multiplies no more than ten numbers. That is O(log n) time. The space is O(log n) for the digits of `n`. The used digits never number more than ten.
