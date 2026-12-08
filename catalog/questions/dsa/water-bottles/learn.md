## Pattern

Replay the trades in your head, then notice that the replay only needs one count.

## Key insight

Every trade takes `num_exchange` empties and gives back one full bottle. Drink that bottle and its empty joins the pile, so the pile shrinks by `num_exchange` minus one per trade. Count the trades instead of replaying them.

## Questions that lead there

1. After you drink the starting bottles, how many empties are in the pile?
2. When can you make a trade, and what do you get for it?
3. Once you drink the new bottle, what does the pile look like?
4. So how much does one trade shrink the pile?
5. Starting from the pile you have, how many trades can you make before it is too small?

## Traps

- **Forgetting the empties from new bottles.** Ask: "Where do the bottles from a trade go after you drink them?" Let them run `chain-trades`.
- **Dividing by the wrong number.** Ask: "With four empties and a three-for-one trade, how many trades fit?" Let them run `exact-split-trap`.
- **Stopping one trade early.** Ask: "What happens when you have exactly `num_exchange` empties?" Let them run `thirteen-thirteen`, where the pile equals `num_exchange` exactly.

## Prerequisites

- Integer division and remainders.
- Following a loop where two counts change together.
