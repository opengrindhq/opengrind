## Pattern

Search over values, not positions: find the smallest value that has enough cells at most it.

## Key insight

For a guessed value, the number of cells at most that value is easy to count, because each row is sorted. That count only grows with the guess. So the guesses can be searched, and the first guess with enough cells is the median.

## Questions that lead there

1. How many cells are there, and which position is the middle?
2. For a guessed value, how many cells are at most it? How would you count that in one sorted row?
3. As the guess grows, does that count go up or down?
4. What is the smallest guess that has enough cells?
5. What range of guesses can you start with?

## Traps

- **Counting only the cells below the guess.** Ask: "Is a cell equal to the guess counted as below it?" Let them run `single-row-distinct`.
- **Forgetting the rows are not sorted together.** Let them run `middle-row-is-small`, where the middle row holds the smallest values.
- **Trusting the middle row alone.** Let them run `wide-matrix`, where the median is in no single row's middle.

## Prerequisites

- Reading a sorted row with a search.
- Searching a range of values by halving it.
