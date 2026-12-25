## Pattern

Greedy pairing: sort the numbers, then pair each one with its neighbour.

## Key insight

The smallest number left counts whoever its partner is, and that partner is lost. So lose the cheapest partner, the next smallest. In sorted order, those two are always neighbours.

## Questions that lead there

1. Show `question`. In a pair such as 5 and -2, which value counts, and what happens to the other?
2. Look at the smallest number, -7. Can you choose a partner that stops it from counting?
3. So whatever joins -7 is lost. Which partner costs you the least?
4. With those two gone, what is the same question about the numbers left? Show `two-smallest`, then step through it.
5. What if the smallest took the largest instead? Show `ends`, then step through it. Which values were lost?
6. Back to the pairing that works. How much scanning does it take for 20,000 numbers?
7. What could you do once, at the start, so the two smallest left are always next to each other?
8. Show `neighbours`, then step through it. Which positions hold the values that count?
9. Suppose someone has a different best pairing. How could you swap partners to get ours without lowering the total?

## Traps

- **Pairing the two ends.** Ask: "Does the smallest number count for more when its partner is large?" Let them run `ends-trap`.
- **Pairing in the order given.** Ask: "Is the first number of each two always the smaller one?" Let them run `input-order-trap`.
- **Adding the odd positions.** Ask: "In a sorted pair, is the first or the second value the one that counts?" Let them run `typical-six`.

## Prerequisites

- Sorting a list of numbers.
- Walking a list two positions at a time.
- Saying why a greedy choice is safe, at least informally.
