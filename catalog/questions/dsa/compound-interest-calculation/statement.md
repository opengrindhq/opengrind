An amount of money, `principal`, earns compound interest. At the end of every period, interest is added to the amount.

The interest for a period is `rate` percent of the amount at the start of that period. That amount includes all the interest added before. So with a rate of 10, each period adds 10 percent of the current amount.

Given `principal`, `rate` and the number of `periods`, return the amount after all the periods. With zero periods, return the principal unchanged.

<figure data-figure="question"></figure>

Your answer is accepted if it differs from the expected amount by at most `10^-6` times that amount. When the expected amount is below 1, a difference of up to `10^-6` is accepted.

## Constraints

- `0 <= principal <= 10^6`, and it may have decimals
- `0 <= rate <= 10`, a percentage for one period, which may have decimals
- `0 <= periods <= 1000`
