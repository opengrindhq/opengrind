## Pattern

Sorting, then comparing a fixed number of blocks of neighbouring values.

## Key insight

A changed value can join the kept ones, so only the kept values set the gap. In sorted order the best kept values sit side by side, and three changes split between the two ends in only four ways.

## Questions that lead there

1. Show `question`. If you change a value, where could you put it so that it never widens the gap?
2. So which values decide the gap? Is there any harm in using all three moves?
3. How would you find the best choice with no cleverness at all? Show `every-choice`, then step through it.
4. How many choices is that for 100,000 values?
5. Suppose you know the smallest value you keep. Which other values should you keep with it?
6. What order would make those values easy to find? Show `smallest-kept`, then step through it. Why can the rest of each row be crossed out?
7. In sorted order, where do the three changed values sit?
8. In how many ways can three changes be shared between the two ends? Show `four-splits`, then step through it.
9. Does that number grow with the list? What does the whole method cost, then?
10. What happens when the list has four or fewer values?

## Traps

- **Changing the three largest.** Ask what is still there at the bottom. Let them run `trap-top-only`.
- **Taking all three from one end.** Ask where the tight group sits. Let them run `trap-ends-only`.
- **Keeping the wrong count.** A block of n minus 2 values means only two were changed. Ask how many values three moves change. Let them run `trap-top-only`.
- **Not putting the values in order.** Blocks of the list as given are not groups of close values. Let them run `trap-ends-only`.
- **Forgetting short lists.** With two values there are no four blocks to read. Let them run `two-values`.

## Prerequisites

- Sorting a list and reading values by position.
- Keeping the smallest of a few candidate answers.
