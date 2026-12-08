## Pattern

Pick the largest items from several piles, where each pile's items shrink as they are taken. The answer is set by one cut-off value, found by searching over values.

## Key insight

The sales are the largest prices from one combined list of prices. So a single cut-off price decides them: sell everything above it, and fill the remaining sales at it. The number of prices above a value falls as the value rises, which lets a search find the cut-off.

## Questions that lead there

1. Each ball's price is a count that drops by one per sale. How many prices does one colour offer, and what are they?
2. If you listed every price from every colour, which of them would the orders take?
3. Is there one price below which everything is sold and above which nothing is?
4. How many prices are above a given value? Does that number rise or fall as the value rises?
5. Once you know the cut-off, how do you add up the prices above it, and what happens to the sales left over?

## Traps

- **Dropping the sales at the cut-off.** They are still sold. Let them run `trap-leftover`.
- **Selling from the biggest pile first.** The best sale can belong to a smaller colour. Let them run `trap-biggest-pile`.
- **Summing from the wrong price.** The prices above the cut-off start at one more than it. Ask what a colour with 4 balls offers if the cut-off is 2. Let them run `typical-skewed`.

## Prerequisites

- Binary search over a monotone quantity, and how to find the smallest value that satisfies a condition.
- Sums of arithmetic series.
- Keeping the modulo until the end, and why 64-bit integers matter for the intermediate products.
