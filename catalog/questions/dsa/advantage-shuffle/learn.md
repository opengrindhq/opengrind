## Pattern

Pair two lists to get as many wins as possible. Sort one list, then decide each position from the strongest opponent down, using the smallest number that can still do a job.

## Key insight

If the largest unused number can't beat the strongest remaining opponent, nothing can. That opponent is lost, so spend the weakest number on it. If the largest unused number can beat it, use that number there: any number that beats the strongest opponent beats every other opponent too, so which winner you spend does not matter.

## Questions that lead there

1. For one position, which numbers can win it? Which numbers can't win it at all?
2. If a number can't win anywhere, where is it least costly to spend it?
3. Which opponent is the hardest to beat? If nothing can beat it, what does that say about it?
4. In what order should you handle the positions, so each decision is final when you make it?
5. What happens if you spend the largest number on a position that a smaller number could also win?

## Traps

- **Pairing by rank.** Matching the k-th smallest with the k-th smallest misses a win. Let them run `rank-trap`.
- **Going in the given order.** The largest number can be wasted on an early position. Let them run `order-trap`.
- **Treating a tie as a win.** A number equal to the opponent loses, so it should not be spent as if it won. Let them run `tie-spends-largest`.

## Prerequisites

- Sorting a list, and sorting positions by a key other than their index.
- Two pointers moving in from both ends of a sorted list.
- The exchange idea: swapping two choices and checking the result is no worse.
