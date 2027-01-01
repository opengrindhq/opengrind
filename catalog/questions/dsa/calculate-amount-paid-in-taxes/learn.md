## Pattern

One pass over ordered ranges, remembering where the last one ended and adding up each range's share.

## Key insight

Every dollar inside one bracket pays the same rate, so count them together. The count runs from the edge before the bracket to its own upper edge, or to the income if that comes first.

## Questions that lead there

1. Show `question`. The income is 6. Which dollars pay 20 percent, and which pay 40?
2. How would you find the tax on one single dollar? Show `one-dollar`, then step through it.
3. Which dollars did the same search and got the same rate?
4. How could you tax all of those at once? What do you need to know about them?
5. How many dollars does a bracket from 2 to 5 hold, when the income goes past it?
6. Now the bracket runs from 5 to 8, but the income is 7. How many dollars are inside?
7. What one value must you carry from each bracket to the next? Show `one-bracket`, then step through it.
8. What happens at a bracket that starts above the income?

## Traps

- **Taxing the whole income at one rate.** Ask what rate the very first dollar pays. Let them run `zero-rate-first`.
- **Skipping the bracket the income ends in.** Ask what happens to the dollars partway into it. Let them run `partial-bracket-trap`.
- **Taxing every bracket from zero.** Ask how many times the first dollar is taxed. Let them run `income-on-edge`.
- **Not stopping above the income.** The count of dollars goes negative and takes tax away. Let them run `example-4`.
- **Dividing whole numbers.** In C++ and Java, `taxed * percent / 100` drops the cents. Let them run `example-1`.

## Prerequisites

- A loop over a list of pairs.
- Percentages: 20 percent of 4 dollars is 0.8 dollars.
