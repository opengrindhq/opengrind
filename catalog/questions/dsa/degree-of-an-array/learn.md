## Pattern

Hash maps filled in one pass: for each value, keep its first position, its last position and its count.

## Key insight

A piece with the top count must hold every copy of some value that has the top count. The shortest such piece runs from that value's first copy to its last.

## Questions that lead there

1. Show `question`. Which value appears most often? Is there only one?
2. Pick a value with the top count. Can a piece reach that count and leave out one of its copies?
3. So where does the shortest piece for that value start, and where does it end? How long is it?
4. How would you find those lengths with nothing clever? Show `rescan`, then step through it.
5. Each row of that grid is at least one full read of the list. What does that cost with 30,000 different values?
6. While reading the list for 11, you also pass 12 and 13. What could you note about them?
7. When a value turns up again, which of first, last and count change? Show `walk`, then step through it.
8. The walk is over. Which stretches may be the answer? Show `choose`, then step through it.
9. The stretch of 12 is the shortest of all. Why is it not the answer?

## Traps

- **Taking the first value with the top count.** Ask: "What if two values tie?" Let them run `tie-first-value`.
- **Returning the count.** Ask whether the copies have to sit next to each other. Let them run `zeros-spread`.
- **Measuring every value.** Ask which values may offer a stretch. In `example-4`, 12 has the shortest stretch but too few copies.
- **Leaving out the + 1.** Ask for the length of a stretch that starts and ends at the same position, as in `example-2`.

## Prerequisites

- Hash maps for counting and for storing positions.
- The difference between a contiguous piece and any choice of entries.
