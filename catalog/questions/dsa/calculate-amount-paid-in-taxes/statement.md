A tax office sorts income into brackets. Bracket `i` is the pair `[upper, percent]`: it covers the money above the edge of the bracket before it, up to `upper`, and that money is taxed at `percent` percent. The first bracket starts at zero.

Given the brackets and an `income`, return the total tax owed. Each dollar of income pays the rate of the bracket it falls in. Income that stops partway through a bracket pays only for the dollars inside it.

Return the tax as a number. An answer within `0.00001` of the true value is accepted.

## Constraints

- `1 <= brackets.length <= 100`
- `brackets[i]` has two values: `[upper, percent]`
- `1 <= upper <= 1000`, and the uppers are strictly increasing
- `0 <= percent <= 100`
- `0 <= income <= 1000`
- The last bracket's upper is at least `income`
