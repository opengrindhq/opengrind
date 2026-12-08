## Pattern

Splitting a segment in the best order. Every piece can be solved on its own, so fill a table over segments, from the shortest to the longest.

## Key insight

Make a piece between two marks. Whichever cut you make first inside it, the two pieces left behind are independent, and each one is the same problem again. The cost of the piece is its length plus the best cost of its two sides.

## Questions that lead there

1. How many different orders are there for 100 cuts? Which of those can you check one by one?
2. When you cut a piece, what do the two new pieces have in common with the old one?
3. If you knew the best cost for every smaller piece, how would you get the best cost for a bigger one?
4. Inside a piece, which cut should be the first? What does each choice leave behind?
5. What do you need to add to the two sides to get the cost of the whole piece?

## Traps

- **Cutting the middle first.** Ask whether the best first cut always sits nearest the middle. Let them run `middle-first-trap`.
- **Making the cuts in the given order.** Ask what the order of the input has to do with the cost. Let them run `given-order-trap`.
- **Forgetting the two ends.** Ask where the first and last piece start and end, since no cut sits at 0 or n. Let them run `min-size`.

## Prerequisites

- Sorting a list of positions.
- Filling a two-dimensional table from smaller entries to larger ones.
