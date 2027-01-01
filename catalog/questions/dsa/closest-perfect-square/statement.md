You get a list of positive whole numbers. For each number, find the closest perfect square and how far away it is.

A perfect square is a whole number multiplied by itself, such as 1, 4, 9 and 16. No number in the list is exactly halfway between two perfect squares, so there is always one closest square. A number that is a perfect square is its own closest square, at distance 0.

<figure data-figure="question"></figure>

Return one pair for each number, in the order given: the closest perfect square, then its distance from the number. A distance is never negative.

## Constraints

- `1 <= len(numbers) <= 50`
- `1 <= numbers[i] <= 10^9`
