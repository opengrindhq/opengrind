## Pattern

Greedy accumulation over sorted items using suffix contribution.

## Key insight

Inserting a dish before an existing set of served dishes shifts all subsequent dishes one position later, increasing each of their multipliers by 1. Thus, adding a dish with score `s` changes the total by the sum of all previously chosen dishes plus `s`. Sorting from highest rating to lowest allows adding dishes greedily as long as the cumulative sum remains positive.

## Questions that lead there

1. If you decide to prepare a specific collection of dishes, what relative serving order maximizes their score?
2. When you prepend an additional dish to a sequence of already chosen dishes, how does each existing dish's contribution change?
3. What is the net change in the total score from adding that new dish?
4. If you process dishes from highest rating to lowest, when does adding another dish stop being beneficial?

## Traps

- **Ignoring negative dishes entirely.** Dishes with negative ratings can still increase the total if they push several high-scoring dishes into later time slots. Check `negative-boost-trap`.
- **Cooking every dish.** Severely negative dishes can reduce the total score more than they boost other dishes. Check `discard-heavy-negative-trap`.
- **All dishes have negative scores.** When no dish can produce a positive total, serving zero dishes yields a score of 0. Check `single-negative`.

## Prerequisites

- Sorting arrays and greedy algorithms.
- Understanding prefix and suffix sums.
