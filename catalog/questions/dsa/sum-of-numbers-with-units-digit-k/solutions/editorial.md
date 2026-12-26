## Fewest coins, one total at a time

Many sets of numbers that end in `k` can add up to the same total. It isn't clear which set is the smallest.

So ask the question for every total, from small to large. Call each number that ends in `k` a coin. To make a total, some coin is added last. Take away each coin that fits, look up the answer for what is left, and add 1 to the smallest. The picture below does this for the second example, `num = 30` and `k = 4`.

<figure data-figure="table"></figure>

This is right because every possible last coin is tried, and each answer it looks up is already final. For `num = 3000` there are about 300 coins, so it takes up to 450,000 look-ups. That runs in time, but it answers 3,000 totals when we asked about one. Time is O(num × coins) and space is O(num).

## Try each count

The table repeats down its columns, so perhaps the last digit decides almost everything. Fix how many numbers we use, and see which totals they can make. The picture below does it for two numbers.

<figure data-figure="two-numbers"></figure>

So a count can make `num` when two things hold:

1. **The last digit matches.** `count` numbers that end in `k` always add up to the last digit of `count × k`.
2. **The smallest total fits.** It is `count` times the smallest number that ends in `k`, and it must be at most `num`.

When both hold, what is missing is a whole number of tens. Add them all to one number: it still ends in `k`.

Now check the counts from 1 upward. The first one that passes both tests is the answer.

<figure data-figure="five-reach"></figure>

### When to stop

Ten counts are enough. Count 11 gives the same last digit as count 1, but a larger smallest total. If count 1 failed, count 11 fails too, and the same goes for 12 and 2. The third example, `num = 7` and `k = 9`, runs through all ten.

<figure data-figure="none-reach"></figure>

### Two zeros to watch

- **`num = 0`** needs no numbers, so return 0 before checking any count.
- **`k = 0`**: the smallest number is 10, since 0 is not positive. Then every total ends in 0. A `num` such as 25 fails all ten counts, and 30 passes at count 1.

### Where it goes wrong

**Taking the largest number that fits.** It feels natural to cover as much of `num` as possible each time. The picture below tries it on the test `seven-copies`.

<figure data-figure="largest-first"></figure>

**Checking only the smallest total.** For `num = 2468` and `k = 6`, one number passes that test, since 6 is at most 2468. But 2468 does not end in 6. Three numbers are needed, because 3 × 6 = 18 ends in 8. The test `digit-trap` catches this.

### Cost

At most ten counts are checked, whatever `num` is. That is O(1) time, and O(1) space for a few variables.
