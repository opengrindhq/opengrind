## Pattern

Dynamic programming on a list, then a sharper state: for each run length, keep only the smallest value that can end a rising run that long, and place each new value with a binary search.

## Key insight

Of two rising runs of the same length, the one that ends lower lets more later values join. So only the smallest end for each length matters. Those ends rise from left to right, so a new value finds its place with a binary search: it lowers the first end that is not smaller than it, or adds a new length when it beats them all.

## Questions that lead there

1. Show `question`. Which values can be kept, in order, so each is smaller than the next? Can both 4s be in one run?
2. If you tried every way to keep or drop each value, how many ways are there for 2,500 values?
3. Every run ends somewhere. What is the longest rising run that ends exactly at a given value? Which earlier values could come just before it?
4. Show `ending-here`, then step through it. Before each step, ask which earlier values are small enough to come first, and what the new best will be. Why does the second 4 get no green cell?
5. That costs a look at every earlier value. When a new value arrives, what does it really need to know about the runs before it?
6. Two runs have the same length and end at 8 and at 10. Which one would you rather keep, and why?
7. So keep one end for each length. Do those ends rise? How would you find where a new value goes?
8. Show `ends`, then step through it. Before each step, ask whether the value lowers an end or adds a length, and which end. When it holds 3 and 10, is that a real run?

## Traps

- **Taking each value that beats the last one kept.** Ask whether keeping a smaller value instead would leave more room. Show greedy and step through it. Let them run `greedy-trap`.
- **Only comparing neighbours.** Ask whether the kept values must sit next to each other. Let them run `neighbours-trap`.
- **Letting equal values count as rising.** Ask what nine 4s should give, and whether the search should find the first end that is bigger or the first that is not smaller. Let them run `all-equal`.
- **Returning the last kept end.** Ask what the number of ends means, and what the last end means. Let them run `example-1`.

## Prerequisites

- Lists and nested loops.
- Binary search for the first item not smaller than a value, in a sorted list.
