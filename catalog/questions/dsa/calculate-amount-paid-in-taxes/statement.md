A tax office splits income into brackets, and each bracket has its own tax rate. Bracket `i` is the pair `[upper, percent]`. It covers the dollars above the bracket before it, up to and including dollar `upper`, and taxes them at `percent` percent. The first bracket starts at zero.

You are given `brackets`, from lowest to highest, and an `income` in whole dollars. Return the total tax. Each dollar of income pays the rate of the bracket it falls in. The income may end partway through a bracket, and then only the dollars inside it are taxed there.

<figure data-figure="question"></figure>

An answer within `0.00001` of the true value is accepted.

## Constraints

- `1 <= brackets.length <= 100`
- `brackets[i]` has two integers: `[upper, percent]`
- `1 <= upper <= 1000`, and the uppers are strictly increasing
- `0 <= percent <= 100`
- `0 <= income <= 1000`
- The last bracket's upper is at least `income`
