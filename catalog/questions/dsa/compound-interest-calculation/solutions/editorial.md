## Grow the amount one period at a time

The rate never changes, yet the interest is different every period. That is because each period charges the rate on a new, larger amount.

So we can't work out one period's interest and multiply it by the number of periods. We need the amount at the start of each period first.

We do know that amount for the first period: it is the principal. Take the rate's percentage of it, add that on, and we have the amount for the second period. Repeat once per period.

The picture below runs this on the fourth example. Watch the top row: the interest itself grows.

<figure data-figure="each-period"></figure>

With zero periods the loop never runs, and the principal comes back unchanged.

### The trap

Charging every period on the principal is simple interest. In the picture it would add 100 each time and end at 1400, not 1464.1.

One period can't show the mistake, because the first period does start from the principal. Test with two or more. A principal of 250 at 0.5 percent for 2 periods gives 252.50625, but simple interest gives 252.5.

### Cost

Each period takes one multiplication, one division and one addition. That is O(n) time for `n` periods, and O(1) space. At most 1000 periods is quick, but the loop does the same kind of step every time. That repetition can be shortened.

## Apply the growth factor once

One period takes the amount and adds `rate` percent of it. At 10 percent, we end up with 110 percent of what we had. That is the amount times 1.1.

In general, one period multiplies the amount by `1 + rate / 100`. This number is called the growth factor. It doesn't depend on the amount, so it is the same in every period.

The picture below starts with that one step. Then it gathers all the multiplications into one.

<figure data-figure="one-factor"></figure>

So the answer is `principal × (1 + rate / 100)^periods`. Every language has a built-in power function for this.

### Why it's correct

The loop computes `amount + amount × rate / 100`, which equals `amount × (1 + rate / 100)`. So after `n` periods, the principal has been multiplied by the same factor `n` times. The order of multiplying doesn't change the result, so we can multiply the factors together first.

The edge cases need no extra code. With zero periods, the power is 1, so the principal comes back unchanged. With a rate of 0, the factor is 1, and any power of 1 is still 1.

### Watch the arithmetic

- **Divide the rate by 100.** The rate comes in percent, so 10 means 0.1. Using `1 + 10` multiplies the money by 11 every period.
- **Keep the 1.** Multiplying by `rate / 100` alone leaves only the interest and loses the money it was earned on.
- **Don't round along the way.** Rounding to two decimals after each period changes the amount that the next period starts from. With a principal of 19.99 at 2.5 percent for 6 periods, that gives 23.18, but the answer is 23.18227.

The loop and the power can differ in their last few digits, because a computer stores most decimals with a tiny error. The accepted difference covers that.

### Cost

A power can be built by squaring: the factor twice, then four times, then eight. That reaches 1000 periods in about ten squarings, so the time is O(log n). For decimal numbers, built-in power functions usually take about the same time whatever the power is. The space is O(1).
