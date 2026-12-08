## Pattern

Walk the prices once and keep the best running result for each stage of the plan, instead of solving the two halves again for every split.

## Key insight

Each day can move the plan forward only one stage: buy, sell, buy again, sell again. If every stage remembers its best cash so far, one pass is enough.

## Questions that lead there

1. How would you solve the case of exactly one trade?
2. Two trades means choosing a split. How many splits are there, and what does each one cost?
3. Moving the split one day on changes the left side only a little. How could you reuse the left answer instead of starting over?
4. What if, after each day, you tracked the best cash you could hold in each stage?
5. Which stage does today's price affect, and which stage's answer depends on the stage before it?
6. Which stage feeds each of the other three, and what should the buy stages hold before any day has been seen?

## Traps

- **Only one trade.** Ask: "Can a second trade fit after the first one is sold?" Let them run `two-dips`.
- **Adding daily rises.** Ask: "Does a trade have to last a single day?" Let them run `rising`.
- **Letting a buy cost nothing.** Ask what a sale could earn before any buy. Let them run `falling`.
- **Taking the best trade first.** Ask what happens when the best single trade spans two good climbs. Let them run `straddle-trap`.

## Prerequisites

- A single pass over an array, keeping a running minimum.
- Reasoning about a few states that change one step at a time, as in a small dynamic-programming table.
