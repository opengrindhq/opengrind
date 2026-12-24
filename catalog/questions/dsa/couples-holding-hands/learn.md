## Pattern

A greedy walk: settle one pair of seats at a time, from left to right, and never go back.

## Key insight

Couples and seat pairs link the people into loops. A settled row has one loop for each couple, and a swap adds at most one loop. Bringing a partner next to the current person always adds one, so no swap is wasted.

## Questions that lead there

1. Show `question`. Which couples are already settled, and which two people would you swap?
2. How would you find the fewest swaps with no cleverness at all? Show `rows-by-swaps`, then step through it.
3. Why is the first settled row it finds the right answer? How many rows could 60 people make?
4. Look at the first pair of seats. If the two people are not a couple, who should sit beside the first one?
5. Show `seat-walk` at its start. Follow the lines and arrows from person 0. Where do you end up?
6. Step once. Which two seats did the swap touch, and what happened to the loop?
7. Can one swap ever cut a loop into three? So how many swaps does a loop of three couples need?
8. Step to the end. Why did the last pair need no swap?
9. How do you find a partner without searching the row, and what must change after each swap?

## Traps

- **Counting the couples that are apart.** Ask: "Can one swap settle two couples?" Let them run `one-swap-trap`.
- **Stopping after one fix.** Ask whether the rest of the row still has couples apart after the first swap. Let them run `loop-of-six`.
- **Forgetting to update the map.** After a swap, is the stored seat of each person still right? Let them run `typical-eight`.
- **Moving on one seat instead of two.** Ask which seats form the next pair. Let them run `all-together`.

## Prerequisites

- Arrays and swapping two elements.
- Using a map from a value to its position.
- Saying why a greedy step is safe, at least informally.
