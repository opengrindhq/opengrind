Write a function that returns the amount a principal grows to under compound interest.

The interest rate is given in percent and is applied once per compounding period. Each period, the rate is a percentage of the amount at the start of that period, and that amount includes all interest added so far. So a rate of 10 adds 10 percent of the current amount each period.

Given the principal, the rate in percent, and the number of periods, return the amount after all periods. With zero periods, the amount is the principal unchanged.

A result is accepted if it differs from the exact amount by at most `10^-6` times the exact amount. When the exact amount is below 1, an absolute difference of `10^-6` is allowed.

## Constraints

- `0 <= principal <= 10^6`
- `0 <= rate <= 10`, a percentage applied once per period
- `0 <= periods <= 1000`
