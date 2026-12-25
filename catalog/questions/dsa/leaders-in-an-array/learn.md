## Pattern

Scan from one end and keep a running maximum, so each item is judged against everything already passed with one comparison.

## Key insight

An element greater than the largest one to its right is greater than all of them, and one that isn't is ruled out by it. Walking from the right, one remembered value is enough to decide each element.

## Questions that lead there

1. Show `question`. The first element is greater than the one right after it. Is it a leader?
2. What is the simplest way to decide for every element? Show `check-each`, then step through it.
3. Look at row 2 of the grid. Why can't that element stop early?
4. If the values fall from left to right, how many comparisons is that for 100,000 elements?
5. Take the element at position 2 again. If you could ask for just one fact about the elements to its right, what would it be?
6. Which way should you walk, so that you already know that fact at each element?
7. What is the first value to beat, and why does the last element need no comparison? Show `one-level`, then step through it.
8. The element at position 3 is level with the shading. Is it a leader?
9. In what order did the leaders come out, and what do you do about it?

## Traps

- **Looking only at the next element.** Ask: "What if a larger value sits two places to the right?" Let them run `neighbour-trap`.
- **Counting ties.** Ask what strictly greater means for the first of two equal values. Let them run `ties-trap`.
- **Starting the remembered value at 0.** Ask what happens when every value is below zero. Let them run `negatives`.
- **Forgetting the order of the answer.** Ask what order the leaders were collected in. Let them run `descending`.

## Prerequisites

- Arrays and a single pass over them, from either end.
- Keeping a value up to date while you scan, such as a maximum.
