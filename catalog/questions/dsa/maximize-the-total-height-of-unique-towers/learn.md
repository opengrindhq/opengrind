## Pattern

Greedy after sorting: go from the highest cap to the lowest, and give each tower the most it can still have.

## Key insight

From the highest cap down, every height below the last one given is free. So the next tower gets its own cap or one less than the last height, whichever is smaller.

## Questions that lead there

1. Show `question`. If every cap were different, what would the answer be?
2. Two towers both want the top height. Does it matter which of them gets it?
3. How would you find a height for the one that loses? Show `walk-down`, then step through it.
4. Look at the last tower there. Could a tower it walked past have moved up instead?
5. What happens to the walking when 100,000 caps are all equal?
6. The order of the towers didn't matter. Which order would save you from searching?
7. In that order, where are the free heights after each tower? Show `step-down`, then step through it.
8. The last tower there skips some free heights. Why can no later tower want them?
9. What if the next height would be zero? Show `no-room`.
10. What if a tower dropped by one and never checked again? Show `dropped-once`, then step through it.

## Traps

- **Dropping a tower only once.** The height below may be taken too. Let them run `all-seven`.
- **Sorting from lowest to highest.** The smallest cap then forces every later tower below it. Let them run `rising-caps`.
- **Forgetting that there may be no answer.** Ask how many different heights exist up to a cap of 1. Let them run `two-ones`.
- **Adding in 32 bits.** In C++ or Java the total overflows. Let them run `all-max-large`.

## Prerequisites

- Sorting a list from highest to lowest.
- A set, for the first approach.
