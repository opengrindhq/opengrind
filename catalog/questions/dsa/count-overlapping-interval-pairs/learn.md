## Pattern

Counting the opposite: count the pairs that miss each other, from sorted starts and sorted ends, and subtract from all pairs.

## Key insight

Two intervals miss each other in only one way: one ends strictly before the other starts. So each start counts the ends before it, and every gap pair is counted once, by its later interval. Which end belongs to which interval makes no difference, so the two lists can be sorted apart.

## Questions that lead there

1. Show question. Which of these lines share a point? Do 1 to 3 and 3 to 4 count?
2. Given two intervals, what single comparison tells you whether they overlap?
3. How would you count with no cleverness at all? Show every-pair, then step through it.
4. How many pairs is that for 100,000 intervals?
5. Intervals can overlap by crossing, by nesting or by touching. In how many ways can they miss each other?
6. Pick one start. How many intervals have already ended by then? Show one-start, then step through it. Did you need to know whose ends those were?
7. You move on to a larger start. What happens to the ends you already passed? Show walk, then step through it.
8. Which of the two intervals counts a gap pair? Could it be counted twice?
9. Now you have the number of gaps. How do you get the answer?
10. What if an end is equal to a start? Find that step in walk. Then show touch, and let them say what went wrong.

## Traps

- **Treating a touch as a gap.** Ask: "Which point do 1 to 2 and 2 to 3 share?" Let them run `touch-chain-trap`.
- **Sorting the starts but not the ends.** The walk stops at a late end and misses earlier ones behind it. Let them run `mixed-shuffle`.
- **Comparing only neighbours after sorting.** One long interval can overlap many others. Let them run `long-over-short`.
- **Counting each pair from both sides.** Ask what the inner loop should start at. Let them run `same-point-pair`.
- **Keeping the total in 32 bits.** Ask how many pairs 100,000 equal intervals make. Let them run `identical-max`.

## Prerequisites

- Sorting a list of numbers.
- The number of pairs among `n` items, `n × (n - 1) / 2`.
- Walking two sorted lists with two indices.
