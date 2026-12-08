## Pattern

Odd/even classes: a free move never changes whether a position is odd or even.

## Key insight

A move of 2 units costs 0 and keeps a chip on the same kind of position (odd or even). This means all even positions can merge onto any even coordinate at zero cost, and all odd positions can merge onto any odd coordinate at zero cost. Transitioning between an even and an odd coordinate costs 1 per chip, so the answer is always `min(even_count, odd_count)`.

## Questions that lead there

1. What is the cost of moving between any two coordinates that have the same parity?
2. If all even chips can reach position 2 for free and all odd chips can reach position 1 for free, what does the remaining problem look like?
3. What is the cheapest way to unite the pile at 2 and the pile at 1?

## Traps

- **Calculating Euclidean distances.** Using absolute distance or medians fails because moving 2 units costs 0 rather than 2; test with `distance-scale-trap`.
- **Moving to the first chip's position.** The first chip might belong to the minority parity group, causing unnecessary moves; test with `minority-first-trap`.

## Prerequisites

- Parity and modular arithmetic (`x % 2`).
- Basic array counting.
