## Pattern

Score each pair as the sum of two parts that depend on one spot each, then walk once and keep the best value of the first part seen so far.

## Key insight

The score of a pair splits into a part from the earlier spot and a part from the later spot. The earlier part can be remembered as a single number, so the later spot can be scored against all earlier spots at once.

## Questions that lead there

1. How many pairs are there on a route of 50,000 spots? What does that cost?
2. Write the score as a sum of two parts, one for each spot. Which part depends only on the earlier spot, and which only on the later one?
3. For a fixed later spot, which earlier spot is best? Does the answer change as the later spot moves?
4. Could you remember the best earlier part as you walk, instead of looking back each time?
5. In what order must you score and update, so that a spot never pairs with itself?

## Traps

- **Two tallest spots.** Ask: "Do the two tallest spots always make the best pair, once the distance counts?" Let them run `tall-spots-far-apart`.
- **Pairing a spot with itself.** Ask: "When you update the best earlier value, which spot has just been added?" Let them run `self-pair-trap`.
- **Only close pairs.** Ask: "Can two spots far apart still make the best pair?" Let them run `ends-are-tall`.

## Prerequisites

- Walking a list while keeping a running maximum.
- Splitting an expression into a part for each variable.
- Reasoning about what must be remembered between steps.
