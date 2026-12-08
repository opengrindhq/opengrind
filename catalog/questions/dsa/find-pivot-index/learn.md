## Pattern

A single pass that keeps a running total, with the other side worked out from a total you already have.

## Key insight

The right side can be found without adding it up again. It is the whole total, minus the left total, minus the number at the position. So each position costs one comparison.

## Questions that lead there

1. Pick a position in a small list. Which two totals decide whether it works?
2. How many numbers do you add for each position? How many positions are there?
3. Which totals change when you move one position to the right?
4. If you know the whole total, what does the right side equal?
5. Where does the number at the position go? It belongs to neither side.

## Traps

- **Counting the number at the position on its left.** Ask: "Which side does this number belong to?" Let them run `pivot-with-value`.
- **Skipping the first position.** Ask: "What is the left total at position 0?" Let them run `pivot-at-start`.
- **Forgetting that the answer is the leftmost.** Let them run `zero-runs-leftmost` and ask which position they return.
- **All zeros.** When every number is 0, every position works. Ask which one they return. Let them run `all-zeros-short`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a total while you walk through a list.
