## Pattern

Repeat one step on a running amount, then replace the repeated multiplying with a power.

## Key insight

Adding `rate` percent is the same as multiplying by `1 + rate / 100`. That number is the same every period, so `n` periods multiply the principal by it `n` times.

## Questions that lead there

1. Show `question`. What do we start with, and what happens in each period?
2. Take 1000 at 10 percent. How much interest does the first period add?
3. Does the second period add the same? What amount is its interest charged on?
4. So what must you know before you can work out a period's interest? Show `each-period`, then step through it.
5. Look along the top row. Why does the interest keep growing when the rate doesn't?
6. What does the loop return when there are zero periods?
7. Show `one-factor` at its first stage. If you add 10 percent to an amount, what single number did you multiply it by?
8. Does that number depend on the amount? Step to the line of boxes. What do you notice on the arrows?
9. Does it matter whether you multiply the principal first or last? Step through the last two stages.
10. How do you write a number multiplied by itself `n` times in code?

## Traps

- **Charging interest on the principal every time.** Ask: "What amount does the second period start from?" Let them run `two-periods-half`. `example-3` has one period, so it can't catch this.
- **Not dividing the rate by 100.** Ask what 10 percent of 1000 is. Let them run `example-1`, where multiplying by 11 twice gives 121000.
- **Multiplying by `rate / 100` alone.** Let them run `example-1`, which then returns 10. Ask where the 1000 went.
- **Rounding after every period.** Rounding to two decimals each time fails `decimal-principal`. Ask which amount the next period starts from.

## Prerequisites

- Percentages as decimals: 10 percent is 0.1.
- A loop that keeps a running amount.
- Powers.
