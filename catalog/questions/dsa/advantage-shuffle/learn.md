## Pattern

Greedy on sorted lists. Settle the strongest opponent first, using only the largest or the smallest number left.

## Key insight

If the largest number left can't beat the strongest opponent left, nothing can, so spend the smallest number there. If it can, it would beat any opponent left, so let it win the hardest one.

## Questions that lead there

1. Show `question`. When does a position count as a win, and what about a tie?
2. Take one weak opponent. Several numbers could beat it. Which would you use, and why?
3. Show `scan`, then step through it. What does each opponent cost us in looks? How many is that for 100,000 positions?
4. What if we sort both lists and pair them in order? Show `by-rank`, then step through it.
5. The smallest number can't win anywhere. Which opponent should it have met?
6. How can you tell that an opponent can't be beaten, with only one comparison?
7. If the largest number can beat the strongest opponent, which other opponents could it beat?
8. So what are the only two choices at each step? Show `strongest-first`, then step through it.
9. How do you put each number back at the right position in the answer?

## Traps

- **Pairing by rank.** Ask which opponent the smallest number faces, and whether it could win. Let them run `rank-trap`.
- **Going in the given order.** Ask whether a smaller number could have won that first position. Let them run `order-trap`.
- **Treating a tie as a win.** Ask what the largest number gains from a tie. Let them run `tie-spends-largest`.
- **Losing the positions.** Sorting the opponents alone forgets where each came from. Ask where the chosen number goes.

## Prerequisites

- Sorting a list, and sorting positions by the value at each one.
- Keeping two positions in a sorted list, one at each end.
- Saying why swapping two choices leaves a result no worse.
