## Pattern

Dynamic programming over how many seconds are used, after sorting by an exchange argument.

## Key insight

A reset at second `s` lowers the final total by exactly what the value has reached, `start + step × s`. So bigger steps take later seconds, and one table gives the best saving for every number of seconds.

## Questions that lead there

1. Show `question`. After one second, which totals can you reach?
2. How would you find the answer with no cleverness? Show `plans`, then step through it.
3. Why is skipping a reset never better? How fast does the list of plans grow?
4. A value is reset at second 3. How much lower is the total at second 3? And at second 10?
5. Would you always reset the biggest value? Show `biggest`, then step through it.
6. Two values will both be reset. Which should go later, and what changes if you swap them?
7. Go through the values from the smallest step up. What are the two choices for each new one?
8. Show `savings`, then step through it. Before each step, ask which box the arrow will come from.
9. How do you get the lowest total for a second from its saving? Show `check`.
10. If one second is enough, must two be enough? Show `halving`.

## Traps

- **Resetting the biggest value each second.** The growing value comes back. Let them run `zero-the-biggest-fails`.
- **Binary searching on the second.** The lowest total can go back up. Let them run `later-is-worse`.
- **Filling the row from second 1 upward.** One value is then reset twice. Let them run `rising-steps`.
- **Taking the biggest step first.** The fast growers then get the early seconds. Let them run `example-3`.

## Prerequisites

- Sorting pairs by one field.
- A table where each entry leaves an item out or puts it in, as in the 0/1 knapsack.
